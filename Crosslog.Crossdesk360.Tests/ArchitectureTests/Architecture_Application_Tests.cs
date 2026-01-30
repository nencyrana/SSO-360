using Crosslog.Crossdesk360.API.Controllers;
using FluentAssertions;
using MediatR;
using Microsoft.AspNetCore.Mvc;
using NetArchTest.Rules;

namespace Crosslog.Crossdesk360.Tests.ArchitectureTests;

public class Architecture_Tests
{
    protected const string DomainNamespace = "Crosslog.Crossdesk360.Domain";
    protected const string ApplicationNamespace = "Application";
    protected const string InfrastructureNamespace = "Infrastructure";
    protected const string DataNamespace = "Data";
    protected const string MessagingNamespace = "Messaging";
    protected const string PresentationNamespace = "Presentation";
    protected const string ApiNamespace = "Api";

}
public class Architecture_Application_Tests : Architecture_Tests
{

    [Fact]
    public void Application_Should_Have_DependOnDomain()
    {

        // Arrange
        var otherProject = new[]
        {
            DomainNamespace
        };

        // Act
        var result = Types
            .InAssembly(Application.AssemblyReference.Assembly)
            .That()
            .HaveNameEndingWith("Handler1")
            .Should()
            .HaveDependencyOnAll(otherProject)
            .GetResult();

        // Assert
        result.IsSuccessful.Should().BeTrue();
    }

    [Fact]
    public void Handlers_ShouldImplementIRequestHandler()
    {
        var result = Types
            .InAssembly(Application.AssemblyReference.Assembly)
             .That()
            .AreClasses() // Consider only classes
            .And()
            .ImplementInterface(typeof(IRequestHandler<,>)) // Ensure the class implements IRequestHandler
            .Should()
            .HaveNameMatching(".*Handler$") // The name of the class should end with "Handler"
            .GetResult();

        result.IsSuccessful.Should().BeTrue();
    }

    [Fact]
    public void Handlers_Validate_Request_Command_Query()
    {
        var result = Types
            .InAssembly(Application.AssemblyReference.Assembly)
             .That()
            .AreClasses() // Consider only classes
            .And()
            .ImplementInterface(typeof(IRequest)) // Ensure the class implements IRequestHandler
            .Should()
            .HaveNameMatching(".*Command$") // The name of the class should end with "Handler"
            .Or()
            .HaveNameMatching(".*Query$") // The name of the class should end with "Handler"
            .GetResult();

        result.IsSuccessful.Should().BeTrue();
    }

    [Fact]
    public void Application_Should_Have_DependOnMediatR()
    {
        // Arrange
        var otherProject = new[]
        {
            "MediatR"
        };

        // Act
        var result = Types
            .InAssembly(Crosslog.Crossdesk360.Application.AssemblyReference.Assembly)
            .That()
            .HaveNameEndingWith("Controller")
            .Should()
            .HaveDependencyOnAll(otherProject)
            .GetResult();

        // Assert
        result.IsSuccessful.Should().BeTrue();
    }

    [Fact]
    public void Controllers_Should_Have_DependancyOnApiResult()
    {
        var result = Types
            .InAssembly(Crosslog.Crossdesk360.Application.AssemblyReference.Assembly)
            .That()
            .AreClasses() // Consider only classes
            .And()
            .Inherit(typeof(ControllerBase)) // The class should inherit from ControllerBase (or a derived controller class)
            .Should()
            .HaveNameMatching(".*Controller$") // The class name should end with "Controller"
            .GetResult();

        // Assert if the test passes
        result.IsSuccessful.Should().BeTrue();
    }

    [Fact]
    public void ControllerClasses_ShouldInheritFromApiControllerBase_ValidateControllerName()
    {
        var result = Types
            .InAssembly(Crosslog.Crossdesk360.API.AssemblyReference.Assembly)
            .That()
            .AreClasses() // Consider only classes
            .And()
            .Inherit(typeof(ApiControllerBase)) // Ensure the class inherits from ApiControllerBase
            .Should()
            .HaveNameMatching(".*Controller$")
            .GetResult();

        // Assert if the test passes
        result.IsSuccessful.Should().BeTrue();
    }



}
