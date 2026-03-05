using QcMetric.Platform.Abstractions.Handlers;
using QcMetric.Platform.Security.Context;
using QcMetric.Training.Application.Common.Interfaces;
using QcMetric.Training.Domain.Entities;
using QcMetric.Training.Domain.Enums;
using QcMetric.Training.Shared.DTOs;
using QcMetric.Training.Shared.DTOs.Requests;
using System.Text.Json;

namespace QcMetric.Training.Application.Features.Exam.Commands;

public class CreateExamCommandHandler : ICommandHandler<CreateExamCommand, ValueDataResponse<ExamDto>>
{
    private readonly IExamRepository _repository;
    private readonly ITenantContextAccessor _tenantAccessor;

    public CreateExamCommandHandler(
        IExamRepository repository,
        ITenantContextAccessor tenantAccessor)
    {
        _repository = repository;
        _tenantAccessor = tenantAccessor;
    }

    public async Task<ValueDataResponse<ExamDto>> HandleAsync(CreateExamCommand request, CancellationToken cancellationToken)
    {
        var userId = _tenantAccessor.TenantContext?.UserId ?? "System";
        var tenantId = _tenantAccessor.TenantContext?.TenantId ?? string.Empty;
        var plantLocationId = _tenantAccessor.TenantContext?.PlantLocationId ?? string.Empty;

        if (string.IsNullOrEmpty(tenantId))
        {
            return ValueDataResponse<ExamDto>.Failure("Invalid tenant information");
        }

        // Validate NumberOfQuestionsInExam when QuestionRandomization is enabled
        if (request.Request.QuestionRandomization && !request.Request.NumberOfQuestionsInExam.HasValue)
        {
            return ValueDataResponse<ExamDto>.Failure("Number of Questions in Exam is required when Question Randomization is enabled");
        }

        var entity = new Domain.Entities.Exam
        {
            Id = Guid.NewGuid(),
            Name = request.Request.Name,
            Description = request.Request.Description,
            CategoryId = request.Request.CategoryId,
            CategoryName = request.Request.CategoryName,
            Functionality = request.Request.Functionality,
            TimerDuration = request.Request.TimerDuration,
            MaxAttempts = request.Request.MaxAttempts,
            PassingPercentage = request.Request.PassingPercentage,
            QuestionRandomization = request.Request.QuestionRandomization,
            NumberOfQuestionsInExam = request.Request.NumberOfQuestionsInExam,
            AllowBackNavigation = request.Request.AllowBackNavigation,
            ShowCorrectAnswers = request.Request.ShowCorrectAnswers,
            ShowScoreImmediately = request.Request.ShowScoreImmediately,
            // Anti-Cheating Controls
            TabSwitchLock = request.Request.TabSwitchLock,
            DisableCopyPaste = request.Request.DisableCopyPaste,
            RandomOptionOrdering = request.Request.RandomOptionOrdering,
            FullScreenMode = request.Request.FullScreenMode,
            Status = ExamStatus.Draft,
            Version = request.Request.Version,
            DisplayOrder = request.Request.DisplayOrder,
            IsActive = true,
            IsArchived = false,
            TenantId = tenantId,
            PlantLocationId = plantLocationId,
            CreatedAt = DateTime.UtcNow,
            CreatedBy = userId,
            IsDeleted = false
        };

        // Add questions if provided
        if (request.Request.Questions != null && request.Request.Questions.Any())
        {
            decimal totalPoints = 0;
            int questionNumber = 1;
            
            foreach (var q in request.Request.Questions)
            {
                var questionType = Enum.TryParse<QuestionType>(q.QuestionType, out var qt) ? qt : QuestionType.SingleChoice;
                
                var question = new ExamQuestion
                {
                    Id = Guid.NewGuid(),
                    ExamId = entity.Id,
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
                
                entity.Questions.Add(question);
                totalPoints += q.Points;
            }

            entity.QuestionCount = entity.Questions.Count;
            entity.TotalPoints = totalPoints;
            
            // Validate NumberOfQuestionsInExam doesn't exceed total questions
            if (request.Request.QuestionRandomization && 
                request.Request.NumberOfQuestionsInExam.HasValue &&
                request.Request.NumberOfQuestionsInExam.Value > entity.QuestionCount)
            {
                return ValueDataResponse<ExamDto>.Failure($"Number of Questions in Exam ({request.Request.NumberOfQuestionsInExam.Value}) cannot exceed total questions ({entity.QuestionCount})");
            }
        }

        // Add exam categories if provided
        if (request.Request.ExamCategories != null && request.Request.ExamCategories.Any())
        {
            foreach (var ec in request.Request.ExamCategories)
            {
                entity.ExamCategories.Add(new ExamCategory
                {
                    Id = Guid.NewGuid(),
                    ExamId = entity.Id,
                    CategoryId = ec.CategoryId,
                    CategoryName = ec.CategoryName,
                    SubCategoryId = ec.SubCategoryId,
                    SubCategoryName = ec.SubCategoryName,
                    TenantId = tenantId,
                    PlantLocationId = plantLocationId,
                    CreatedAt = DateTime.UtcNow,
                    CreatedBy = userId,
                    IsDeleted = false
                });
            }
        }

        var created = await _repository.AddAsync(entity);
        var dto = ExamMapper.ToDto(created);

        return ValueDataResponse<ExamDto>.Success(dto, "Exam created successfully");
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
