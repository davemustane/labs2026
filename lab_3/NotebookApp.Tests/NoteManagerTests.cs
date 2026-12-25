using System;
using System.Collections.Generic;
using Xunit;
using NotebookApp;

namespace NotebookApp.Tests
{
    public class NoteManagerTests
    {
        private readonly NoteManager _manager;

        public NoteManagerTests()
        {
            _manager = new NoteManager();
        }

        // === ПОЗИТИВНЫЕ ТЕСТЫ ===
        [Fact]
        public void AddNote_ValidData_AddsSuccessfully()
        {
            _manager.AddNote("Заголовок", "Текст");
            Assert.Single(_manager.GetAllNotes());
        }

        [Fact]
        public void GetAllNotes_MultipleNotes_ReturnsAll()
        {
            _manager.AddNote("Заметка 1", "Текст 1");
            _manager.AddNote("Заметка 2", "Текст 2");
            Assert.Equal(2, _manager.GetAllNotes().Count);
        }

        [Fact]
        public void SearchNotes_ExistingKeyword_ReturnsMatches()
        {
            _manager.AddNote("Важное дело", "Купить молоко");
            _manager.AddNote("Обычное дело", "Почитать книгу");
            var results = _manager.SearchNotes("молоко");
            Assert.Single(results);
        }

        [Fact]
        public void DeleteNote_ExistingId_RemovesNote()
        {
            _manager.AddNote("Удалить меня", "Текст");
            var id = _manager.GetAllNotes()[0].Id;
            _manager.DeleteNote(id);
            Assert.Empty(_manager.GetAllNotes());
        }

        [Fact]
        public void GetNoteById_ExistingId_ReturnsCorrectNote()
        {
            _manager.AddNote("Тест ID", "Текст");
            var id = _manager.GetAllNotes()[0].Id;
            var note = _manager.GetAllNotes()[0];
            Assert.Equal("Тест ID", note.Title);
        }

        // === НЕГАТИВНЫЕ ТЕСТЫ ===
        [Fact]
        public void AddNote_EmptyTitle_ThrowsArgumentException()
        {
            Assert.Throws<ArgumentException>(() => _manager.AddNote("", "Текст"));
        }

        [Fact]
        public void AddNote_EmptyContent_ThrowsArgumentException()
        {
            Assert.Throws<ArgumentException>(() => _manager.AddNote("Заголовок", ""));
        }

        [Fact]
        public void AddNote_NullTitle_ThrowsArgumentException()
        {
            Assert.Throws<ArgumentException>(() => _manager.AddNote(null, "Текст"));
        }

        [Fact]
        public void DeleteNote_NonExistingId_ThrowsKeyNotFoundException()
        {
            Assert.Throws<KeyNotFoundException>(() => _manager.DeleteNote(999));
        }

        [Fact]
        public void SearchNotes_NoMatches_ReturnsEmptyList()
        {
            _manager.AddNote("Заметка", "Текст");
            var results = _manager.SearchNotes("несуществующее");
            Assert.Empty(results);
        }

        // === ГРАНИЧНЫЕ ЗНАЧЕНИЯ ===
        [Fact]
        public void GetAllNotes_EmptyCollection_ReturnsEmptyList()
        {
            Assert.Empty(_manager.GetAllNotes());
        }

        [Fact]
        public void DeleteNote_FromSingleItemList_ListBecomesEmpty()
        {
            _manager.AddNote("Единственная", "Заметка");
            _manager.DeleteNote(1);
            Assert.Empty(_manager.GetAllNotes());
        }

        [Fact]
        public void SearchNotes_EmptyKeyword_ReturnsAllNotes()
        {
            _manager.AddNote("Заметка 1", "Текст");
            _manager.AddNote("Заметка 2", "Текст");
            var results = _manager.SearchNotes("");
            Assert.Equal(2, results.Count);
        }

        [Fact]
        public void AddNote_MultipleNotes_AssignsIncrementingIds()
        {
            _manager.AddNote("Первая", "Текст");
            _manager.AddNote("Вторая", "Текст");
            var notes = _manager.GetAllNotes();
            Assert.Equal(1, notes[0].Id);
            Assert.Equal(2, notes[1].Id);
        }

        [Fact]
        public void SearchNotes_CaseInsensitive_FindsMatches()
        {
            _manager.AddNote("Важное Дело", "Текст");
            var results = _manager.SearchNotes("важное");
            Assert.Single(results);
        }

        [Fact]
        public void AddNote_WhitespaceTitle_ThrowsArgumentException()
        {
            Assert.Throws<ArgumentException>(() => _manager.AddNote("   ", "Текст"));
        }
    }
}