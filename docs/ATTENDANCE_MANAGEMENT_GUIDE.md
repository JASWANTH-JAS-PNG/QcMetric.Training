# Attendance Management Guide - Classroom Training System

## 📊 Overview

This guide explains how to manage attendance for classroom training sessions. The attendance system provides comprehensive tracking of participant attendance with support for multiple status types and audit trails.

---

## 🔄 Attendance Workflow

```
1. Create Classroom with Sessions & Participants
   ↓
2. Session Starts
   ↓
3. Retrieve Session Participants (GET)
   ↓
4. Mark Attendance for Participants (POST)
   ↓
5. View Attendance Records (GET)
   ↓
6. (Optional) Finalize Attendance & Generate Certificates
```

---

## 👥 Attendance Status Types

| Status | Code | Display | Use Case |
|--------|------|---------|----------|
| Not Marked | `NotMarked` | Not Marked | Default - attendance not yet recorded |
| Present | `Present` | Present | Participant attended |
| Absent | `Absent` | Absent | Participant did not attend (no excuse) |
| Excused | `Excused` | Excused | Absent but with valid reason (approved leave) |
| Late | `Late` | Late | Attended but arrived late |

---

## 1️⃣ Step 1: Get Session Participants (Before Marking Attendance)

### Request
```http
GET /api/v1/classrooms/{classroomId}/sessions/{sessionId}/participants
```

### Example Request
```http
GET /api/v1/classrooms/550e8400-e29b-41d4-a716-446655440000/sessions/550e8400-e29b-41d4-a716-446655440000/participants
```

### Response - Success
```json
{
  "result": [
    {
      "id": "660e8400-e29b-41d4-a716-446655440001",
      "sessionId": "550e8400-e29b-41d4-a716-446655440000",
      "userId": "USR001",
      "employeeId": "EMP001",
      "fullName": "John Doe",
      "department": "Engineering",
      "email": "john.doe@company.com",
      "attendanceStatus": "NotMarked",
      "attendanceStatusDisplay": "Not Marked",
      "assignedAt": "2025-02-26T10:00:00Z",
      "assignedBy": "ADMIN001",
      "assignedByName": "Admin User",
      "notificationSent": true,
      "notificationSentAt": "2025-02-26T10:05:00Z"
    },
    {
      "id": "660e8400-e29b-41d4-a716-446655440002",
      "sessionId": "550e8400-e29b-41d4-a716-446655440000",
      "userId": "USR002",
      "employeeId": "EMP002",
      "fullName": "Jane Smith",
      "department": "Marketing",
      "email": "jane.smith@company.com",
      "attendanceStatus": "NotMarked",
      "attendanceStatusDisplay": "Not Marked",
      "assignedAt": "2025-02-26T10:00:00Z",
      "assignedBy": "ADMIN001",
      "assignedByName": "Admin User",
      "notificationSent": true,
      "notificationSentAt": "2025-02-26T10:05:00Z"
    },
    {
      "id": "660e8400-e29b-41d4-a716-446655440003",
      "sessionId": "550e8400-e29b-41d4-a716-446655440000",
      "userId": "USR003",
      "employeeId": "EMP003",
      "fullName": "Mike Johnson",
      "department": "Sales",
      "email": "mike.johnson@company.com",
      "attendanceStatus": "NotMarked",
      "attendanceStatusDisplay": "Not Marked",
      "assignedAt": "2025-02-26T10:00:00Z",
      "assignedBy": "ADMIN001",
      "assignedByName": "Admin User",
      "notificationSent": true,
      "notificationSentAt": "2025-02-26T10:05:00Z"
    }
  ],
  "isSuccess": true,
  "affectedRecords": 3,
  "endUserMessage": "3 participant(s) retrieved successfully",
  "validationErrors": []
}
```

---

## 2️⃣ Step 2: Mark Attendance

### Request
```http
POST /api/v1/classrooms/{classroomId}/sessions/{sessionId}/attendance
```

### Example Request with Various Attendance Statuses

```json
{
  "sessionId": "550e8400-e29b-41d4-a716-446655440000",
  "attendanceRecords": [
    {
      "participantId": "660e8400-e29b-41d4-a716-446655440001",
      "userId": "USR001",
      "attendanceStatus": "Present",
      "notes": "Attended entire session"
    },
    {
      "participantId": "660e8400-e29b-41d4-a716-446655440002",
      "userId": "USR002",
      "attendanceStatus": "Late",
      "notes": "Arrived 15 minutes late due to traffic"
    },
    {
      "participantId": "660e8400-e29b-41d4-a716-446655440003",
      "userId": "USR003",
      "attendanceStatus": "Absent",
      "notes": "No prior notification"
    }
  ]
}
```

### Response - Success
```json
{
  "result": [
    {
      "id": "770e8400-e29b-41d4-a716-446655440001",
      "sessionId": "550e8400-e29b-41d4-a716-446655440000",
      "participantId": "660e8400-e29b-41d4-a716-446655440001",
      "userId": "USR001",
      "employeeId": "EMP001",
      "fullName": "John Doe",
      "department": "Engineering",
      "attendanceStatus": "Present",
      "notes": "Attended entire session",
      "attendanceMarkedAt": "2025-02-26T14:30:00Z",
      "attendanceMarkedBy": "TRAINER001"
    },
    {
      "id": "770e8400-e29b-41d4-a716-446655440002",
      "sessionId": "550e8400-e29b-41d4-a716-446655440000",
      "participantId": "660e8400-e29b-41d4-a716-446655440002",
      "userId": "USR002",
      "employeeId": "EMP002",
      "fullName": "Jane Smith",
      "department": "Marketing",
      "attendanceStatus": "Late",
      "notes": "Arrived 15 minutes late due to traffic",
      "attendanceMarkedAt": "2025-02-26T14:30:00Z",
      "attendanceMarkedBy": "TRAINER001"
    },
    {
      "id": "770e8400-e29b-41d4-a716-446655440003",
      "sessionId": "550e8400-e29b-41d4-a716-446655440000",
      "participantId": "660e8400-e29b-41d4-a716-446655440003",
      "userId": "USR003",
      "employeeId": "EMP003",
      "fullName": "Mike Johnson",
      "department": "Sales",
      "attendanceStatus": "Absent",
      "notes": "No prior notification",
      "attendanceMarkedAt": "2025-02-26T14:30:00Z",
      "attendanceMarkedBy": "TRAINER001"
    }
  ],
  "isSuccess": true,
  "affectedRecords": 3,
  "endUserMessage": "Attendance marked successfully for 3 participant(s)",
  "validationErrors": []
}
```

---

## ❌ Response - Validation Errors

### Example: Invalid Attendance Status
```json
{
  "result": null,
  "isSuccess": false,
  "affectedRecords": 0,
  "endUserMessage": "Invalid attendance data. Please check the request body.",
  "validationErrors": [
    {
      "name": "AttendanceRecords[0].AttendanceStatus",
      "description": "Attendance status must be one of: NotMarked, Present, Absent, Excused, Late"
    }
  ]
}
```

### Example: Empty Attendance Records
```json
{
  "result": null,
  "isSuccess": false,
  "affectedRecords": 0,
  "endUserMessage": "Invalid attendance data. Please check the request body.",
  "validationErrors": [
    {
      "name": "AttendanceRecords",
      "description": "At least one attendance record is required"
    }
  ]
}
```

---

## 📋 Detailed Request Examples

### Scenario 1: Marking Present & Absent
```json
{
  "sessionId": "550e8400-e29b-41d4-a716-446655440000",
  "attendanceRecords": [
    {
      "participantId": "660e8400-e29b-41d4-a716-446655440001",
      "userId": "USR001",
      "attendanceStatus": "Present"
    },
    {
      "participantId": "660e8400-e29b-41d4-a716-446655440002",
      "userId": "USR002",
      "attendanceStatus": "Absent"
    }
  ]
}
```

### Scenario 2: Marking with Various Reasons
```json
{
  "sessionId": "550e8400-e29b-41d4-a716-446655440000",
  "attendanceRecords": [
    {
      "participantId": "660e8400-e29b-41d4-a716-446655440001",
      "userId": "USR001",
      "attendanceStatus": "Present",
      "notes": "Participated actively"
    },
    {
      "participantId": "660e8400-e29b-41d4-a716-446655440002",
      "userId": "USR002",
      "attendanceStatus": "Late",
      "notes": "Arrived 20 minutes late"
    },
    {
      "participantId": "660e8400-e29b-41d4-a716-446655440003",
      "userId": "USR003",
      "attendanceStatus": "Excused",
      "notes": "Medical appointment - pre-approved"
    },
    {
      "participantId": "660e8400-e29b-41d4-a716-446655440004",
      "userId": "USR004",
      "attendanceStatus": "Absent",
      "notes": "No show"
    }
  ]
}
```

### Scenario 3: Full Session Attendance (All Present)
```json
{
  "sessionId": "550e8400-e29b-41d4-a716-446655440000",
  "attendanceRecords": [
    {
      "participantId": "660e8400-e29b-41d4-a716-446655440001",
      "userId": "USR001",
      "attendanceStatus": "Present"
    },
    {
      "participantId": "660e8400-e29b-41d4-a716-446655440002",
      "userId": "USR002",
      "attendanceStatus": "Present"
    },
    {
      "participantId": "660e8400-e29b-41d4-a716-446655440003",
      "userId": "USR003",
      "attendanceStatus": "Present"
    },
    {
      "participantId": "660e8400-e29b-41d4-a716-446655440004",
      "userId": "USR004",
      "attendanceStatus": "Present"
    },
    {
      "participantId": "660e8400-e29b-41d4-a716-446655440005",
      "userId": "USR005",
      "attendanceStatus": "Present"
    }
  ]
}
```

---

## 📊 Data Model: Attendance Record

### ClassroomSessionParticipant (During Session)
```csharp
{
  "id": "Guid",                          // Unique participant ID
  "sessionId": "Guid",                   // Session reference
  "userId": "string",                    // User ID from TenantUsers
  "employeeId": "string",                // Employee ID
  "fullName": "string",                  // Participant name
  "department": "string",                // Department
  "email": "string",                     // Email for notifications
  "attendanceStatus": "Present|Absent|Excused|Late|NotMarked",  // Current status
  "assignedAt": "DateTime",              // When assigned to session
  "assignedBy": "string",                // Who assigned
  "notificationSent": "bool",            // Notification flag
  "notificationSentAt": "DateTime"       // When notification sent
}
```

### ClassroomAttendance (Finalized Record)
```csharp
{
  "id": "Guid",                          // Unique attendance record ID
  "sessionId": "Guid",                   // Session reference
  "participantId": "Guid",               // Participant reference
  "userId": "string",                    // User ID
  "employeeId": "string",                // Employee ID
  "fullName": "string",                  // Full name (cached)
  "department": "string",                // Department (cached)
  "attendanceStatus": "string",          // Final attendance status
  "notes": "string",                     // Attendance notes
  "attendanceMarkedAt": "DateTime",      // When attendance was marked
  "attendanceMarkedBy": "string",        // Who marked it
  "lastModifiedAt": "DateTime",          // Last update time
  "lastModifiedBy": "string"             // Who made last update
}
```

---

## 🔑 Key Features

1. **Multiple Attendance Statuses**: Present, Absent, Excused, Late, Not Marked
2. **Audit Trail**: Track who marked attendance and when
3. **Flexible Notes**: Capture reasons for absence or special circumstances
4. **Bulk Operations**: Mark attendance for multiple participants in one request
5. **Validation**: Automatic validation of attendance status values
6. **Tenant Isolation**: Complete data separation per tenant
7. **Soft Delete Support**: No data is permanently deleted

---

## ⚠️ Validation Rules

### Attendance Record Validation
- ✅ `ParticipantId` - Required
- ✅ `UserId` - Required
- ✅ `AttendanceStatus` - Required, must be one of: NotMarked, Present, Absent, Excused, Late
- ✅ `Notes` - Optional, max 500 characters
- ✅ At least 1 attendance record required per request

### Status Validation
Valid statuses: `NotMarked`, `Present`, `Absent`, `Excused`, `Late`

Invalid request will return 400 with validation details.

---

## 🎯 Best Practices

1. **Always Retrieve Participants First**: Use GET endpoint to get current participant list before marking attendance
2. **Include Notes**: Add notes for Late/Absent/Excused statuses for audit trail
3. **Mark Attendance Soon After Session**: Mark attendance while information is fresh
4. **Batch Operations**: Mark multiple participants in one API call for efficiency
5. **Validate Responses**: Check `isSuccess` flag before processing results
6. **Handle Errors Gracefully**: Use validation errors for user feedback

---

## 🔄 Complete Workflow Example

### 1. Create Classroom with Participants
```json
POST /api/v1/classrooms
{
  "trainingCatalogueId": "550e8400-e29b-41d4-a716-446655440000",
  "sessions": [
    {
      "sessionName": "Module 1",
      "sessionNumber": 1,
      "platformType": "Virtual",
      "assignedTrainerId": "TRAINER001",
      "startDateTime": "2025-02-26T10:00:00Z",
      "duration": 2,
      "durationUnit": "Hours",
      "maxParticipants": 20,
      "participants": [
        {
          "userId": "USR001",
          "employeeId": "EMP001",
          "fullName": "John Doe",
          "department": "Engineering"
        },
        {
          "userId": "USR002",
          "employeeId": "EMP002",
          "fullName": "Jane Smith",
          "department": "Marketing"
        }
      ]
    }
  ]
}
```

### 2. Get Session Participants
```http
GET /api/v1/classrooms/550e8400-e29b-41d4-a716-446655440000/sessions/550e8400-e29b-41d4-a716-446655440000/participants
```

### 3. Mark Attendance After Session
```json
POST /api/v1/classrooms/550e8400-e29b-41d4-a716-446655440000/sessions/550e8400-e29b-41d4-a716-446655440000/attendance
{
  "sessionId": "550e8400-e29b-41d4-a716-446655440000",
  "attendanceRecords": [
    {
      "participantId": "660e8400-e29b-41d4-a716-446655440001",
      "userId": "USR001",
      "attendanceStatus": "Present"
    },
    {
      "participantId": "660e8400-e29b-41d4-a716-446655440002",
      "userId": "USR002",
      "attendanceStatus": "Late",
      "notes": "Arrived 10 minutes late"
    }
  ]
}
```

---

## 📞 Support

For issues or questions, contact:
- API Documentation: See Swagger UI at `/swagger`
- Error Details: Check response `validationErrors` array
- Audit Trail: Review `attendanceMarkedAt` and `attendanceMarkedBy` fields
