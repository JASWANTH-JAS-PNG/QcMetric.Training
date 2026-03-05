using QcMetric.Platform.Abstractions.Handlers;
using QcMetric.Platform.Security.Context;
using QcMetric.Training.Application.Common.Interfaces;
using QcMetric.Training.Domain.Entities;
using QcMetric.Training.Domain.Enums;
using QcMetric.Training.Shared.DTOs;
using QcMetric.Training.Shared.DTOs.Requests;
using System.Text.Json;

namespace QcMetric.Training.Application.Features.Exam.Commands;

public class UpdateExamCommandHandler : ICommandHandler<UpdateExamCommand, ValueDataResponse<ExamDto>>
{
    private readonly IExamRepository _repository;
    private readonly ITenantContextAccessor _tenantAccessor;

    public UpdateExamCommandHandler(
        IExamRepository repository,
        ITenantContextAccessor tenantAccessor)
    {
        _repository = repository;
        _tenantAccessor = tenantAccessor;
    }

    public async Task<ValueDataResponse<ExamDto>> HandleAsync(UpdateExamCommand request, CancellationToken cancellationToken)
    {
        var userId = _tenantAccessor.TenantContext?.UserId ?? "System";
        var tenantId = _tenantAccessor.TenantContext?.TenantId ?? string.Empty;
        var plantLocationId = _tenantAccessor.TenantContext?.PlantLocationId ?? string.Empty;

        if (string.IsNullOrEmpty(tenantId))
        {
            return ValueDataResponse<ExamDto>.Failure("Invalid tenant information");
        }

        var existing = await _repository.GetByIdWithQuestionsAsync(request.Id, Guid.Parse(tenantId));
        if (existing == null)
        {
            return ValueDataResponse<ExamDto>.Failure("Exam not found");
        }

        // Check if exam is archived
        if (existing.IsArchived)
        {
            return ValueDataResponse<ExamDto>.Failure("Cannot edit an archived exam");
        }

        // Check if exam is editable (only Draft or Submitted)
        if (existing.Status != ExamStatus.Draft && existing.Status != ExamStatus.Submitted)
        {
            return ValueDataResponse<ExamDto>.Failure("Only Draft or Submitted exams can be edited");
        }

        // Validate NumberOfQuestionsInExam when QuestionRandomization is enabled
        if (request.Request.QuestionRandomization && !request.Request.NumberOfQuestionsInExam.HasValue)
        {
            return ValueDataResponse<ExamDto>.Failure("Number of Questions in Exam is required when Question Randomization is enabled");
        }

        // Update basic properties
        existing.Name = request.Request.Name;
        existing.Description = request.Request.Description;
        existing.CategoryId = request.Request.CategoryId;
        existing.CategoryName = request.Request.CategoryName;
        existing.Functionality = request.Request.Functionality;
        existing.TimerDuration = request.Request.TimerDuration;
        existing.MaxAttempts = request.Request.MaxAttempts;
        existing.PassingPercentage = request.Request.PassingPercentage;
        existing.QuestionRandomization = request.Request.QuestionRandomization;
        existing.NumberOfQuestionsInExam = request.Request.NumberOfQuestionsInExam;
        existing.AllowBackNavigation = request.Request.AllowBackNavigation;
        existing.ShowCorrectAnswers = request.Request.ShowCorrectAnswers;
        existing.ShowScoreImmediately = request.Request.ShowScoreImmediately;
        // Anti-Cheating Controls
        existing.TabSwitchLock = request.Request.TabSwitchLock;
        existing.DisableCopyPaste = request.Request.DisableCopyPaste;
        existing.RandomOptionOrdering = request.Request.RandomOptionOrdering;
        existing.FullScreenMode = request.Request.FullScreenMode;
        existing.Version = request.Request.Version;
        existing.DisplayOrder = request.Request.DisplayOrder;
        existing.IsActive = request.Request.IsActive;
        existing.UpdatedAt = DateTime.UtcNow;
        existing.UpdatedBy = userId;

        // Replace questions if provided
        if (request.Request.Questions != null)
        {
            var newQuestions = new List<ExamQuestion>();
            decimal totalPoints = 0;
            int questionNumber = 1;

            foreach (var q in request.Request.Questions)
            {
                var questionType = Enum.TryParse<QuestionType>(q.QuestionType, out var qt) ? qt : QuestionType.SingleChoice;
                
                var question = new ExamQuestion
                {
                    Id = q.Id ?? Guid.NewGuid(),
                    ExamId = existing.Id,
                    QuestionNumber = questionNumber++,
                    QuestionText = q.QuestionText,
                    QuestionType = questionType,
                    Points = q.Points,
                    AllowPartialCredit = q.AllowPartialCredit,
                    Explanation = q.Explanation,
                    ImageUrl = q.ImageUrl,
                    CorrectAnswer = BuildCorrectAnswer(q, questionType),
                    DisplayOrder = q.DisplayOrder,
                    IsRequired = q.IsRequired,
                    IsActive = q.IsActive,
                    TenantId = tenantId,
                    PlantLocationId = plantLocationId,
                    CreatedAt = DateTime.UtcNow,
                    CreatedBy = userId,
                    IsDeleted = false
                };
                
                // Add Options for choice-based questions
                if (q.Options != null && q.Options.Any())
                {
                    int optionOrder = 0;
                    foreach (var opt in q.Options)
                    {
                        question.Options.Add(new ExamQuestionOption
                        {
                            Id = Guid.NewGuid(),
                            ExamQuestionId = question.Id,
                            Text = opt.Text,
                            IsCorrect = opt.IsCorrect,
                            ImageUrl = opt.ImageUrl,
                            DisplayOrder = optionOrder++,
                            IsActive = true,
                            TenantId = tenantId,
                            PlantLocationId = plantLocationId,
                            CreatedAt = DateTime.UtcNow,
                            CreatedBy = userId,
                            IsDeleted = false
                        });
                    }
                }
                
                // Add Matching Items for Matching questions
                if (questionType == QuestionType.Matching && 
                    q.MatchingLeftItems != null && q.MatchingRightItems != null)
                {
                    int matchOrder = 0;
                    for (int i = 0; i < Math.Min(q.MatchingLeftItems.Count, q.MatchingRightItems.Count); i++)
                    {
                        question.MatchingItems.Add(new ExamQuestionMatchingItem
                        {
                            Id = Guid.NewGuid(),
                            ExamQuestionId = question.Id,
                            LeftText = q.MatchingLeftItems[i].Text,
                            RightText = q.MatchingRightItems[i].Text,
                            DisplayOrder = matchOrder++,
                            IsActive = true,
                            TenantId = tenantId,
                            PlantLocationId = plantLocationId,
                            CreatedAt = DateTime.UtcNow,
                            CreatedBy = userId,
                            IsDeleted = false
                        });
                    }
                }
                
                // Add Order Items for ArrangeInOrder questions
                if (questionType == QuestionType.ArrangeInOrder && q.OrderItems != null)
                {
                    int orderPosition = 0;
                    foreach (var orderItem in q.OrderItems)
                    {
                        question.OrderItems.Add(new ExamQuestionOrderItem
                        {
                            Id = Guid.NewGuid(),
                            ExamQuestionId = question.Id,
                            Text = orderItem.Text,
                            CorrectPosition = orderItem.CorrectPosition > 0 ? orderItem.CorrectPosition : ++orderPosition,
                            DisplayOrder = orderPosition,
                            IsActive = true,
                            TenantId = tenantId,
                            PlantLocationId = plantLocationId,
                            CreatedAt = DateTime.UtcNow,
                            CreatedBy = userId,
                            IsDeleted = false
                        });
                    }
                }

                newQuestions.Add(question);
                totalPoints += q.Points;
            }

            await _repository.ReplaceQuestionsAsync(existing.Id, newQuestions);
            existing.QuestionCount = newQuestions.Count;
            existing.TotalPoints = totalPoints;
            
            // Validate NumberOfQuestionsInExam doesn't exceed total questions
            if (request.Request.QuestionRandomization && 
                request.Request.NumberOfQuestionsInExam.HasValue &&
                request.Request.NumberOfQuestionsInExam.Value > existing.QuestionCount)
            {
                return ValueDataResponse<ExamDto>.Failure($"Number of Questions in Exam ({request.Request.NumberOfQuestionsInExam.Value}) cannot exceed total questions ({existing.QuestionCount})");
            }
        }

        var updated = await _repository.UpdateAsync(existing);

        // Replace exam categories if provided
        if (request.Request.ExamCategories != null)
        {
            var newCategories = request.Request.ExamCategories.Select(ec => new ExamCategory
            {
                Id = Guid.NewGuid(),
                ExamId = existing.Id,
                CategoryId = ec.CategoryId,
                CategoryName = ec.CategoryName,
                SubCategoryId = ec.SubCategoryId,
                SubCategoryName = ec.SubCategoryName,
                TenantId = tenantId,
                PlantLocationId = plantLocationId,
                CreatedAt = DateTime.UtcNow,
                CreatedBy = userId,
                IsDeleted = false
            }).ToList();

            await _repository.ReplaceExamCategoriesAsync(existing.Id, newCategories);
        }
        
        // Re-fetch with questions and categories
        var withQuestions = await _repository.GetByIdWithQuestionsAsync(updated.Id, Guid.Parse(tenantId));
        var dto = ExamMapper.ToDto(withQuestions ?? updated);

        return ValueDataResponse<ExamDto>.Success(dto, "Exam updated successfully");
    }

    private static string? BuildCorrectAnswer(ExamQuestionInput q, QuestionType questionType)
    {
        // Only FillInBlank uses CorrectAnswer field now
        if (questionType == QuestionType.FillInBlank)
        {
            var fillData = new
            {
                Answer = q.CorrectAnswer,
                AlternativeAnswers = q.AlternativeAnswers
            };
            return JsonSerializer.Serialize(fillData);
        }
        
        return q.CorrectAnswer;
    }
}
