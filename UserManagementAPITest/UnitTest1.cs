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









