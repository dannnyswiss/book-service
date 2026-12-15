using System;
using System.Data.Entity;
using System.Linq;
using System.Net;
using System.Net.Http;
using System.Text;
using System.Threading.Tasks;
using System.Web.Http;
using System.Web.Mvc;
using BookService.Controllers;
using BookService.Models;
using Microsoft.VisualStudio.TestTools.UnitTesting;
using Newtonsoft.Json.Linq;

namespace BookService.Tests
{
    [TestClass]
    public class HomeControllerTests
    {
        [TestMethod]
        public void The_home_page_has_its_title()
        {
            var result = (ViewResult)new HomeController().Index();

            Assert.AreEqual("The Book Service - Home", result.ViewBag.Title);
        }
    }

    /// <summary>Runs the Web API in memory against a real LocalDB database.</summary>
    [TestClass]
    public class ApiTests
    {
        private HttpClient _client;

        [TestInitialize]
        public void Start()
        {
            // A fresh database with the sample data for every test.
            using (var context = new BookServiceContext())
            {
                context.Database.Delete();
            }
            Database.SetInitializer(new MigrateDatabaseToLatestVersion<BookServiceContext, Migrations.Configuration>());
            using (var context = new BookServiceContext())
            {
                context.Database.Initialize(force: true);
            }

            var config = new HttpConfiguration();
            WebApiConfig.Register(config);
            _client = new HttpClient(new HttpServer(config)) { BaseAddress = new Uri("http://test/") };
        }

        [TestCleanup]
        public void Stop() => _client.Dispose();

        [ClassCleanup]
        public static void RemoveDatabase()
        {
            using (var context = new BookServiceContext())
            {
                context.Database.Delete();
            }
        }

        private static StringContent Json(object value) =>
            new StringContent(JObject.FromObject(value).ToString(), Encoding.UTF8, "application/json");

        private async Task<JArray> List(string path) => JArray.Parse(await _client.GetStringAsync(path));

        [TestMethod]
        public async Task Lists_the_sample_books_with_their_authors()
        {
            var books = await List("api/books");

            Assert.AreEqual(5, books.Count);
            Assert.AreEqual("Seth Godin", (string)books.First(b => (string)b["Title"] == "Linchpin")["AuthorName"]);
        }

        [TestMethod]
        public async Task Shows_one_book_in_detail()
        {
            var book = JObject.Parse(await _client.GetStringAsync("api/books/1"));

            Assert.AreEqual("Linchpin", (string)book["Title"]);
            Assert.AreEqual(2010, (int)book["Year"]);
        }

        [TestMethod]
        public async Task An_unknown_book_is_not_found()
        {
            Assert.AreEqual(HttpStatusCode.NotFound, (await _client.GetAsync("api/books/999")).StatusCode);
        }

        [TestMethod]
        public async Task A_book_can_be_added()
        {
            var response = await _client.PostAsync("api/books", Json(new { Title = "Tribes", Year = 2008, Price = 12.5, AuthorId = 1 }));

            Assert.AreEqual(HttpStatusCode.Created, response.StatusCode);
            Assert.AreEqual("Seth Godin", (string)JObject.Parse(await response.Content.ReadAsStringAsync())["AuthorName"]);
            Assert.AreEqual(6, (await List("api/books")).Count);
        }

        [TestMethod]
        public async Task A_book_for_an_unknown_author_is_refused()
        {
            var response = await _client.PostAsync("api/books", Json(new { Title = "Orphan", Year = 2000, Price = 1, AuthorId = 999 }));

            Assert.AreEqual(HttpStatusCode.BadRequest, response.StatusCode);
        }

        [TestMethod]
        public async Task Adding_a_book_cannot_create_an_author_on_the_side()
        {
            await _client.PostAsync("api/books",
                Json(new { Title = "Extra", Year = 2000, Price = 1, AuthorId = 1, Author = new { Name = "Sneaked In" } }));

            Assert.AreEqual(3, (await List("api/authors")).Count);
        }

        [TestMethod]
        public async Task An_author_can_be_added_and_removed()
        {
            var created = await _client.PostAsync("api/authors", Json(new { Name = "New Author" }));
            var id = (int)JObject.Parse(await created.Content.ReadAsStringAsync())["Id"];

            Assert.AreEqual(HttpStatusCode.OK, (await _client.DeleteAsync($"api/authors/{id}")).StatusCode);
            Assert.AreEqual(HttpStatusCode.NotFound, (await _client.GetAsync($"api/authors/{id}")).StatusCode);
        }

        [TestMethod]
        public async Task Changing_a_missing_author_is_not_found()
        {
            var response = await _client.PutAsync("api/authors/999", Json(new { Id = 999, Name = "Nobody" }));

            Assert.AreEqual(HttpStatusCode.NotFound, response.StatusCode);
        }
    }
}
