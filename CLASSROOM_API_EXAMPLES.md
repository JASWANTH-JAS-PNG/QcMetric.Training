# Classroom API JSON Request Examples

## 1. Create Classroom Request (Complete Object Example)

### POST /api/v1/classrooms

```json
{
  "trainingId": "3fa85f64-5717-4562-b3fc-2c963f66afa6",
  "notes": "Important training session for Q1 2025. Please ensure all participants have laptops.",
  "trainers": [
    {
      "trainerId": "trainer-001",
      "trainerName": "John Smith",
      "trainerEmail": "john.smith@company.com",
      "department": "Quality Assurance",
      "phoneNumber": "+1-555-0123"
    },
    {
      "trainerId": "trainer-002",
      "trainerName": "Sarah Johnson",
      "trainerEmail": "sarah.johnson@company.com",
      "department": "Training & Development",
      "phoneNumber": "+1-555-0124"
    }
  ],
  "sessions": [
    {
      "sessionName": "Session 1 - Introduction",
      "sessionNumber": 1,
      "platformType": "Virtual",
      "virtualLink": "https://teams.microsoft.com/l/meetup-join/19%3ameeting_abc123",
      "location": "Online - Microsoft Teams",
      "startDateTime": "2025-02-15T09:00:00Z",
      "duration": 2,
      "durationUnit": "Hours",
      "assignedTrainerId": "trainer-001",
      "participants": [
        {
          "userId": "user-001",
          "employeeId": "EMP001",
          "fullName": "Alice Williams",
          "department": "Quality Control",
          "email": "alice.williams@company.com",
          "phoneNumber": "+1-555-1001",
          "jobTitle": "QC Analyst"
        },
        {
          "userId": "user-002",
          "employeeId": "EMP002",
          "fullName": "Bob Martinez",
          "department": "Quality Control",
          "email": "bob.martinez@company.com",
          "phoneNumber": "+1-555-1002",
          "jobTitle": "Senior QC Specialist"
        },
        {
          "userId": "user-003",
          "employeeId": "EMP003",
          "fullName": "Carol Davis",
          "department": "Production",
          "email": "carol.davis@company.com",
          "phoneNumber": "+1-555-1003",
          "jobTitle": "Production Supervisor"
        }
      ]
    },
    {
      "sessionName": "Session 2 - Advanced Topics",
      "sessionNumber": 2,
      "platformType": "Physical",
      "roomName": "Conference Room A",
      "roomCapacity": 25,
      "location": "Building 1, 3rd Floor, Room 301",
      "startDateTime": "2025-02-16T09:00:00Z",
      "duration": 3,
      "durationUnit": "Hours",
      "assignedTrainerId": "trainer-002",
      "participants": [
        {
          "userId": "user-001",
          "employeeId": "EMP001",
          "fullName": "Alice Williams",
          "department": "Quality Control",
          "email": "alice.williams@company.com",
          "phoneNumber": "+1-555-1001",
          "jobTitle": "QC Analyst"
        },
        {
          "userId": "user-004",
          "employeeId": "EMP004",
          "fullName": "David Brown",
          "department": "Quality Assurance",
          "email": "david.brown@company.com",
          "phoneNumber": "+1-555-1004",
          "jobTitle": "QA Manager"
        },
        {
          "userId": "user-005",
          "employeeId": "EMP005",
          "fullName": "Emma Wilson",
          "department": "Production",
          "email": "emma.wilson@company.com",
          "phoneNumber": "+1-555-1005",
          "jobTitle": "Production Coordinator"
        }
      ]
    },
    {
      "sessionName": "Session 3 - Hands-on Workshop",
      "sessionNumber": 3,
      "platformType": "Physical",
      "roomName": "Training Lab B",
      "roomCapacity": 15,
      "location": "Building 2, 1st Floor, Lab B",
      "startDateTime": "2025-02-17T13:00:00Z",
      "duration": 4,
      "durationUnit": "Hours",
      "assignedTrainerId": "trainer-001",
      "participants": [
        {
          "userId": "user-002",
          "employeeId": "EMP002",
          "fullName": "Bob Martinez",
          "department": "Quality Control",
          "email": "bob.martinez@company.com",
          "phoneNumber": "+1-555-1002",
          "jobTitle": "Senior QC Specialist"
        },
        {
          "userId": "user-003",
          "employeeId": "EMP003",
          "fullName": "Carol Davis",
          "department": "Production",
          "email": "carol.davis@company.com",
          "phoneNumber": "+1-555-1003",
          "jobTitle": "Production Supervisor"
        }
      ]
    }
  ]
}
```

---

## 2. Update Classroom Request

### PUT /api/v1/classrooms/{id}

```json
{
  "id": "8d7f5e4c-1234-5678-9abc-def012345678",
  "notes": "Updated notes: Session moved to larger room due to increased attendance.",
  "trainers": [
    {
      "trainerId": "trainer-001",
      "trainerName": "John Smith",
      "trainerEmail": "john.smith@company.com",
      "department": "Quality Assurance",
      "phoneNumber": "+1-555-0123"
    },
    {
      "trainerId": "trainer-003",
      "trainerName": "Michael Chen",
      "trainerEmail": "michael.chen@company.com",
      "department": "Operations",
      "phoneNumber": "+1-555-0125"
    }
  ],
  "sessions": [
    {
      "id": "session-001",
      "sessionName": "Session 1 - Updated",
      "sessionNumber": 1,
      "platformType": "Virtual",
      "virtualLink": "https://zoom.us/j/123456789",
      "startDateTime": "2025-02-15T10:00:00Z",
      "duration": 3,
      "durationUnit": "Hours",
      "assignedTrainerId": "trainer-001"
    }
  ]
}
```

---

## 3. Assign Participants to Session

### POST /api/v1/classrooms/sessions/{sessionId}/participants

```json
{
  "sessionId": "9e8f6d5c-2345-6789-abcd-ef0123456789",
  "participants": [
    {
      "userId": "user-006",
      "employeeId": "EMP006",
      "fullName": "Frank Anderson",
      "department": "IT Department",
      "email": "frank.anderson@company.com",
      "phoneNumber": "+1-555-1006",
      "jobTitle": "IT Support Specialist"
    },
    {
      "userId": "user-007",
      "employeeId": "EMP007",
      "fullName": "Grace Taylor",
      "department": "Human Resources",
      "email": "grace.taylor@company.com",
      "phoneNumber": "+1-555-1007",
      "jobTitle": "HR Coordinator"
    },
    {
      "userId": "user-008",
      "employeeId": "EMP008",
      "fullName": "Henry Garcia",
      "department": "Safety",
      "email": "henry.garcia@company.com",
      "phoneNumber": "+1-555-1008",
      "jobTitle": "Safety Officer"
    }
  ]
}
```

---

## 4. Mark Attendance

### POST /api/v1/classrooms/sessions/{sessionId}/attendance

```json
{
  "sessionId": "9e8f6d5c-2345-6789-abcd-ef0123456789",
  "attendanceRecords": [
    {
      "participantId": "participant-001",
      "userId": "user-001",
      "isPresent": true,
      "notes": "Attended on time, active participation"
    },
    {
      "participantId": "participant-002",
      "userId": "user-002",
      "isPresent": true,
      "notes": "Arrived 5 minutes late, fully engaged"
    },
    {
      "participantId": "participant-003",
      "userId": "user-003",
      "isPresent": false,
      "notes": "Absent - Medical emergency"
    },
    {
      "participantId": "participant-004",
      "userId": "user-004",
      "isPresent": true,
      "notes": null
    }
  ]
}
```

---

## 5. Reassign Participant to Another Session

### POST /api/v1/classrooms/participants/reassign

```json
{
  "participantId": "participant-003",
  "currentSessionId": "session-001",
  "newSessionId": "session-002",
  "reason": "Participant has schedule conflict on original date. Moved to next available session."
}
```

---

## 6. Schedule Classroom (Draft → Scheduled)

### POST /api/v1/classrooms/{classroomId}/schedule

```json
{
  "classroomId": "8d7f5e4c-1234-5678-9abc-def012345678",
  "sendNotifications": true
}
```

---

## 7. Cancel Classroom

### POST /api/v1/classrooms/{classroomId}/cancel

```json
{
  "classroomId": "8d7f5e4c-1234-5678-9abc-def012345678",
  "reason": "Training postponed due to trainer unavailability. Will be rescheduled for next quarter.",
  "sendNotifications": true
}
```

---

## 8. Remove Participant from Session

### DELETE /api/v1/classrooms/sessions/{sessionId}/participants/{participantId}

```json
{
  "participantId": "participant-005",
  "sessionId": "session-002",
  "reason": "Employee resigned from company"
}
```

---

## 9. Finalize Attendance

### POST /api/v1/classrooms/sessions/{sessionId}/attendance/finalize

```json
{
  "sessionId": "9e8f6d5c-2345-6789-abcd-ef0123456789"
}
```

---

## Key Benefits of Sending Complete Objects:

### ✅ **Advantages:**
1. **Rich Data** - Send all user information in one request
2. **Data Validation** - Validate complete user details upfront
3. **Offline Capability** - Frontend can work with cached user data
4. **Reduced Round-trips** - No need to fetch user details separately
5. **Audit Trail** - Capture exactly what was submitted (names, emails, etc.)
6. **Historical Accuracy** - If user changes name/email later, classroom has original data

### ⚠️ **Considerations:**
- **Payload Size** - Larger requests (but usually negligible)
- **Data Consistency** - Ensure frontend sends current user data
- **Validation** - Backend should still verify UserIds exist in system

---

## Response Examples:

### Success Response (201 Created):
```json
{
  "result": "8d7f5e4c-1234-5678-9abc-def012345678",
  "isSuccess": true,
  "affectedRecords": 1,
  "endUserMessage": "Classroom created successfully",
  "links": [],
  "validationErrors": []
}
```

### Validation Error Response (400 Bad Request):
```json
{
  "result": null,
  "isSuccess": false,
  "affectedRecords": 0,
  "endUserMessage": "Invalid classroom data. Please check the request body.",
  "links": [],
  "validationErrors": [
    {
      "name": "Trainers[0].TrainerEmail",
      "description": "Invalid email format"
    },
    {
      "name": "Sessions[0].VirtualLink",
      "description": "Virtual link is required when platform type is 'Virtual'"
    },
    {
      "name": "Sessions[1].Participants",
      "description": "At least one participant must be assigned"
    }
  ]
}
```
