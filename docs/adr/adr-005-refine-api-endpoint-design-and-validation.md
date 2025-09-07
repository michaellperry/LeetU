# Refine API Endpoint Design and Business Logic Validation

Date: 2023-03-30

## Status

Accepted

## Context

As LeetU's API matured, I identified inconsistencies in endpoint naming conventions and potential data integrity issues. The student-course relationship management needed better validation to prevent duplicate enrollments, and the API endpoints should follow consistent RESTful naming patterns. Without these improvements, the API would be harder to use and could allow invalid data states that would complicate the business logic.

## Decision

I implemented two key architectural improvements:

1. **Endpoint Standardization**: De-pluralized certain endpoints to follow consistent REST conventions (e.g., `/student/{id}/course` instead of `/students/{id}/courses`)
2. **Business Logic Validation**: Added comprehensive checks in the service layer to prevent:
   - Duplicate course assignments to the same student
   - Enrollment attempts for non-existent students or courses
   - Invalid relationship states in the database

The changes included:
- Modified controller routing to use singular resource names
- Enhanced `StudentService.SetStudentCourseAsync()` with validation logic
- Added custom exception `CourseAlreadyAssignedException` for clear error handling
- Updated repository methods to support relationship validation queries

## Consequences

**Positive Outcomes:**
- **API Consistency**: Standardized endpoint naming improves developer experience
- **Data Integrity**: Prevents invalid relationship states in the database
- **Error Clarity**: Custom exceptions provide clear feedback to API consumers
- **Business Rule Enforcement**: Service layer validates domain rules before persistence
- **Maintainability**: Centralized validation logic is easier to modify and test

**Negative Outcomes:**
- **Breaking Changes**: Existing API consumers may need to update their integrations
- **Migration Complexity**: Clients using old endpoint paths need updates
- **Increased Complexity**: Additional validation adds processing overhead
- **Error Handling**: New exception types require proper client-side handling

These refinements enhance the LeetU API's reliability and usability while establishing patterns for consistent RESTful design and robust business logic validation in .NET Web APIs.