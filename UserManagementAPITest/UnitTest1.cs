using NUnit.Framework;
using UserManagementAPI.Controllers;
using UserManagementAPI.Models;
using Microsoft.AspNetCore.Mvc;
using System.Collections.Generic;

namespace UserManagementAPI.Tests
{
    [TestFixture]
    public class UsersControllerTests
    {
        private UsersController _controller;

        [SetUp]
        public void Setup()
        {
            _controller = new UsersController();
        }

       

        [Test]
        public void Create_ShouldAddUserSuccessfully()
        {
            var newUser = new User { Username = "john", Email = "john@example.com", Role = "Admin" };
            var result = _controller.Create(newUser);
            Assert.IsInstanceOf<CreatedAtActionResult>(result.Result);
            var createdUser = (result.Result as CreatedAtActionResult).Value as User;
            Assert.AreEqual("john", createdUser.Username);
        }

       

        [Test]
        public void GetById_ShouldReturnNotFound_WhenUserDoesNotExist()
        {
            var result = _controller.GetById(999);
            Assert.IsInstanceOf<NotFoundResult>(result.Result);
        }

    }
}











//node

//{

//    stage("Git Checkout") 

//    { git "https://github.com/VigneshBabu18/CICDDemo.git" 

//    } 

////     stage("Build Project") 

////     { 

////         bat 'dotnet build' 

////     } 

////     stage("Test Project") 

////     { bat 'dotnet test' 

////     } 

////   stage("SonarQube Analysis") {

////         bat 'dotnet sonarscanner begin /k:"FantasyWeb" /d:sonar.host.url="http://localhost:9000"  /d:sonar.token="sqp_595da13bbbd9ee100e124d757e2a640a76df7754"'

////         bat 'dotnet build'

////         bat 'dotnet sonarscanner end /d:sonar.token="sqp_595da13bbbd9ee100e124d757e2a640a76df7754"'

//// }

//dir("WebAppJenkins"){

//    stage("Docker Containeraization"){

//        bat "docker build -t fantasywebappdemo ."

//        bat "docker run -d -p 8082:80 --name fantasywebappdemo_container fantasywebappdemo"

//    }

//}

//}
