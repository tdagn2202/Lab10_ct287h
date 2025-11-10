using Xunit;
using Microsoft.AspNetCore.Mvc;
using FinalLabWeb.Attributes;
using FinalLabWeb.Models;
using Microsoft.EntityFrameworkCore;
using System.Collections.Generic;
using System.Linq;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc.ViewFeatures;
using Moq;
using System.IO;
using System;

namespace FinalLabChecker
{
    public class StaffControllerTests : IDisposable
    {
        private readonly StaffController _controller;
        private readonly AppDbContext _context;

        public StaffControllerTests()
        {
            var options = new DbContextOptionsBuilder<AppDbContext>()
                .UseInMemoryDatabase(databaseName: $"TestDatabase_{Guid.NewGuid()}")
                .Options;

            _context = new AppDbContext(options);
            
            // Seed test data
            _context.Staffs.AddRange(
                new Staff 
                { 
                    Id = 1, 
                    StaffId = "STF001",
                    Name = "Alice Nguyen",
                    Email = "alice@example.com",
                    Phone = "0901234567",
                    StartDate = new DateTime(2023, 1, 15),
                    PhotoPath = "/uploads/alice.jpg",
                    CreatedAt = DateTime.Now,
                    UpdatedAt = null
                },
                new Staff 
                { 
                    Id = 2, 
                    StaffId = "STF002",
                    Name = "Bob Tran",
                    Email = "bob@example.com",
                    Phone = "0912345678",
                    StartDate = new DateTime(2023, 3, 20),
                    PhotoPath = null,
                    CreatedAt = DateTime.Now,
                    UpdatedAt = null
                }
            );
            _context.SaveChanges();

            _controller = new StaffController(_context);
            
            // Mock TempData to avoid NullReferenceException
            var tempData = new TempDataDictionary(
                new DefaultHttpContext(),
                Mock.Of<ITempDataProvider>()
            );
            _controller.TempData = tempData;
        }

        #region Index Tests

        [Fact]
        public void Index_Returns_ViewResult_WithListOfStaff()
        {
            // Act
            var result = _controller.Index();

            // Assert
            var viewResult = Assert.IsType<ViewResult>(result);
            var model = Assert.IsAssignableFrom<IEnumerable<Staff>>(viewResult.Model);
            Assert.Equal(2, model.Count());
        }

        [Fact]
        public void Index_Returns_EmptyList_WhenNoStaff()
        {
            // Arrange
            _context.Staffs.RemoveRange(_context.Staffs);
            _context.SaveChanges();

            // Act
            var result = _controller.Index();

            // Assert
            var viewResult = Assert.IsType<ViewResult>(result);
            var model = Assert.IsAssignableFrom<IEnumerable<Staff>>(viewResult.Model);
            Assert.Empty(model);
        }

        #endregion

        #region Details Tests

        [Fact]
        public void Details_Returns_NotFound_When_StaffNotExists()
        {
            // Arrange
            int nonExistentId = 999;

            // Act
            var result = _controller.Details(nonExistentId);

            // Assert
            Assert.IsType<NotFoundResult>(result);
        }

        [Fact]
        public void Details_Returns_ViewResult_WithStaff()
        {
            // Arrange
            int staffId = 1;

            // Act
            var result = _controller.Details(staffId);

            // Assert
            var viewResult = Assert.IsType<ViewResult>(result);
            var model = Assert.IsType<Staff>(viewResult.Model);
            Assert.Equal("Alice Nguyen", model.Name);
            Assert.Equal("STF001", model.StaffId);
            Assert.Equal("alice@example.com", model.Email);
        }

        [Fact]
        public void Details_Returns_Staff_WithNullPhotoPath()
        {
            // Arrange
            int staffId = 2;

            // Act
            var result = _controller.Details(staffId);

            // Assert
            var viewResult = Assert.IsType<ViewResult>(result);
            var model = Assert.IsType<Staff>(viewResult.Model);
            Assert.Null(model.PhotoPath);
        }

        #endregion

        #region Create GET Tests

        [Fact]
        public void Create_GET_Returns_ViewResult()
        {
            // Act
            var result = _controller.Create();

            // Assert
            Assert.IsType<ViewResult>(result);
        }

        #endregion

        #region Create POST Tests

        [Fact]
        public void Create_POST_AddsStaff_WhenModelStateIsValid()
        {
            // Arrange
            var newStaff = new Staff
            {
                StaffId = "STF003",
                Name = "Charlie Brown",
                Email = "charlie@example.com",
                Phone = "0923456789",
                StartDate = new DateTime(2024, 1, 10),
                CreatedAt = DateTime.Now
            };

            // Act
            var result = _controller.Create(newStaff, null!);

            // Assert
            var redirectResult = Assert.IsType<RedirectToActionResult>(result);
            Assert.Equal("Index", redirectResult.ActionName);
            Assert.Equal(3, _context.Staffs.Count());
            Assert.Equal("Staff added successfully!", _controller.TempData["SuccessMessage"]);
        }

        [Fact]
        public void Create_POST_SavesPhotoPath_WhenPhotoUploaded()
        {
            // Arrange
            var newStaff = new Staff
            {
                StaffId = "STF004",
                Name = "Diana Prince",
                Email = "diana@example.com",
                Phone = "0934567890",
                StartDate = new DateTime(2024, 2, 15),
                CreatedAt = DateTime.Now
            };

            var mockPhoto = new Mock<IFormFile>();
            var content = "fake image content";
            var fileName = "test.jpg";
            var ms = new MemoryStream();
            var writer = new StreamWriter(ms);
            writer.Write(content);
            writer.Flush();
            ms.Position = 0;

            mockPhoto.Setup(f => f.FileName).Returns(fileName);
            mockPhoto.Setup(f => f.Length).Returns(ms.Length);
            mockPhoto.Setup(f => f.CopyTo(It.IsAny<Stream>())).Callback<Stream>(stream => ms.CopyTo(stream));

            // Act
            var result = _controller.Create(newStaff, mockPhoto.Object);

            // Assert
            var addedStaff = _context.Staffs.FirstOrDefault(s => s.StaffId == "STF004");
            Assert.NotNull(addedStaff);
            Assert.Equal("/uploads/test.jpg", addedStaff.PhotoPath);
        }

        [Fact]
        public void Create_POST_ReturnsView_WhenModelStateIsInvalid()
        {
            // Arrange
            var invalidStaff = new Staff
            {
                StaffId = "STF005",
                // Missing required fields
            };
            _controller.ModelState.AddModelError("Name", "Required");

            // Act
            var result = _controller.Create(invalidStaff, null!);

            // Assert
            var viewResult = Assert.IsType<ViewResult>(result);
            Assert.Equal(invalidStaff, viewResult.Model);
        }

        [Fact]
        public void Create_POST_DoesNotSavePhoto_WhenPhotoIsNull()
        {
            // Arrange
            var newStaff = new Staff
            {
                StaffId = "STF006",
                Name = "Eve Adams",
                Email = "eve@example.com",
                Phone = "0945678901",
                StartDate = new DateTime(2024, 3, 20),
                CreatedAt = DateTime.Now
            };

            // Act
            var result = _controller.Create(newStaff, null!);

            // Assert
            var addedStaff = _context.Staffs.FirstOrDefault(s => s.StaffId == "STF006");
            Assert.NotNull(addedStaff);
            Assert.Null(addedStaff.PhotoPath);
        }

        [Fact]
        public void Create_POST_DoesNotSavePhoto_WhenPhotoLengthIsZero()
        {
            // Arrange
            var newStaff = new Staff
            {
                StaffId = "STF007",
                Name = "Frank Miller",
                Email = "frank@example.com",
                Phone = "0956789012",
                StartDate = new DateTime(2024, 4, 25),
                CreatedAt = DateTime.Now
            };

            var mockPhoto = new Mock<IFormFile>();
            mockPhoto.Setup(f => f.Length).Returns(0);

            // Act
            var result = _controller.Create(newStaff, mockPhoto.Object);

            // Assert
            var addedStaff = _context.Staffs.FirstOrDefault(s => s.StaffId == "STF007");
            Assert.NotNull(addedStaff);
            Assert.Null(addedStaff.PhotoPath);
        }

        [Fact]
        public void Create_POST_PreservesAllStaffProperties()
        {
            // Arrange
            var startDate = new DateTime(2024, 5, 30);
            var createdAt = DateTime.Now;
            var newStaff = new Staff
            {
                StaffId = "STF008",
                Name = "Grace Hopper",
                Email = "grace@example.com",
                Phone = "0967890123",
                StartDate = startDate,
                CreatedAt = createdAt,
                UpdatedAt = null
            };

            // Act
            var result = _controller.Create(newStaff, null!);

            // Assert
            var addedStaff = _context.Staffs.FirstOrDefault(s => s.StaffId == "STF008");
            Assert.NotNull(addedStaff);
            Assert.Equal("STF008", addedStaff.StaffId);
            Assert.Equal("Grace Hopper", addedStaff.Name);
            Assert.Equal("grace@example.com", addedStaff.Email);
            Assert.Equal("0967890123", addedStaff.Phone);
            Assert.Equal(startDate, addedStaff.StartDate);
        }

        #endregion

        public void Dispose()
        {
            _context.Database.EnsureDeleted();
            _context.Dispose();
        }
    }
}