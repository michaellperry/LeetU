# Implement Data Mapping Layer for Clean Separation of Concerns

Date: 2023-06-03

## Status

Accepted

## Context

As LeetU's architecture solidified with distinct layers for domain models and data entities, I needed a clean way to transform data between these layers without coupling them. The service layer was handling transformation logic inline, which violated separation of concerns and made testing more difficult. Without dedicated mappers, the codebase would become harder to maintain as the domain grew, and changes to entity structures would ripple through multiple layers.

## Decision

I implemented a dedicated data mapping layer with the following components:

1. **EntityToModel Mappers**: Transform EF Core entities to domain models (DTOs)
2. **ModelToEntity Mappers**: Transform domain models back to entities for persistence
3. **Generic Mapping Methods**: Support for different model types with type-safe transformations
4. **Address Field Mapping**: Specialized methods for address fields integrated into Student entities

The mapper classes include:
- `EntityToModel.CreateStudentFromEntity<T>()` for student transformations
- `ModelToEntity` methods for converting models back to entities
- Support for address field mapping in students
- Type-safe generic methods to handle different model implementations

## Consequences

**Positive Outcomes:**
- **Clean Separation**: Domain models remain independent of database concerns
- **Maintainability**: Mapping logic is centralized and easy to modify
- **Testability**: Mappers can be unit tested independently
- **Reusability**: Generic methods support multiple model types
- **Type Safety**: Compile-time validation of mapping operations

**Negative Outcomes:**
- **Additional Complexity**: Another layer adds to the architectural complexity
- **Performance Overhead**: Transformation operations add processing time
- **Maintenance Burden**: Mappers need updates when entities or models change
- **Learning Curve**: Developers need to understand the mapping patterns

This mapping layer ensures clean separation between LeetU's domain and infrastructure layers while providing a maintainable and testable approach to data transformation in Clean Architecture.