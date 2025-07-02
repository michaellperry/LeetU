using LeetU.Models;

namespace LeetU.Services.Mappers;

/// <summary>
/// Entity to Model mapping. In another example I will use AutoMapper.
/// </summary>
internal static class ModelToEntity
{
    public static Data.Entities.Course CreateEntityFromCourse(Course course)
    {
        if (course == null)
            throw new ArgumentNullException(nameof(course));

        return new Data.Entities.Course()
        {
            Id = course.Id,
            Name = course.Name,
            Description = course.Description,
            StartDate = course.StartDate.ToShortDateString()
        };
    }

    public static Data.Entities.Course UpdateEntityFromCourse(Data.Entities.Course courseEntity, Course courseModel)
    {
        if (courseEntity == null)
            throw new ArgumentNullException(nameof(courseEntity));

        if (courseModel == null)
            throw new ArgumentNullException(nameof(courseModel));
            
        courseEntity.Name = courseModel.Name;
        courseEntity.Description = courseModel.Description;
        courseEntity.StartDate = courseModel.StartDate.ToShortDateString();
        return courseEntity;
    }

    public static Data.Entities.Student UpdateEntityFromStudent(Data.Entities.Student student, Student studentModel)
    {
        if (student == null)
            throw new ArgumentNullException(nameof(student));

        if (studentModel == null)
            throw new ArgumentNullException(nameof(studentModel));

        student.Name = studentModel.Name;
        student.Surname = studentModel.Surname;
        student.Sex = (int) studentModel.Sex;
        student.DateOfBirth = studentModel.DateOfBirth.ToShortDateString();

        return student;
    }

    // Create a student entity from a student model
    public static Data.Entities.Student CreateEntityFromStudent(Student student)
    {
        if (student == null)
            throw new ArgumentNullException(nameof(student));

        return new Data.Entities.Student()
        {
            Id = student.Id,
            Name = student.Name,
            Surname = student.Surname,
            DateOfBirth = student.DateOfBirth.ToShortDateString(),
            Sex = (long) student.Sex,
        };
    }

    public static Data.Entities.Test CreateEntityFromTest(Models.Test test)
    {
        if (test == null)
            throw new ArgumentNullException(nameof(test));

        return new Data.Entities.Test()
        {
            Id = test.Id,
            Name = test.Name,
            DateAdministered = test.DateAdministered,
            GradePortion = test.GradePortion,
            CourseId = test.CourseId
        };
    }

    public static Data.Entities.Test UpdateEntityFromTest(Data.Entities.Test testEntity, Models.Test testModel)
    {
        if (testEntity == null)
            throw new ArgumentNullException(nameof(testEntity));

        if (testModel == null)
            throw new ArgumentNullException(nameof(testModel));

        testEntity.Name = testModel.Name;
        testEntity.DateAdministered = testModel.DateAdministered;
        testEntity.GradePortion = testModel.GradePortion;
        testEntity.CourseId = testModel.CourseId;

        return testEntity;
    }

    public static Data.Entities.StudentTestGrade CreateEntityFromStudentTestGrade(Models.StudentTestGrade model)
    {
        if (model == null)
            throw new ArgumentNullException(nameof(model));

        return new Data.Entities.StudentTestGrade()
        {
            Id = model.Id,
            StudentCourseId = model.StudentCourseId,
            TestId = model.TestId,
            Grade = model.Grade
        };
    }

    public static Data.Entities.StudentTestGrade UpdateEntityFromStudentTestGrade(Data.Entities.StudentTestGrade entity, Models.StudentTestGrade model)
    {
        if (entity == null)
            throw new ArgumentNullException(nameof(entity));

        if (model == null)
            throw new ArgumentNullException(nameof(model));

        entity.StudentCourseId = model.StudentCourseId;
        entity.TestId = model.TestId;
        entity.Grade = model.Grade;

        return entity;
    }
}