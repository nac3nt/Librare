import { Component, OnInit } from '@angular/core';
import { CommonModule } from '@angular/common';
import { FormBuilder, FormGroup, ReactiveFormsModule, Validators } from '@angular/forms';
import { BookService } from '../services/book.service';
import { Book } from '../models/book.model';

import { AuthService } from '../services/auth';

@Component({
    selector: 'app-books',
    standalone: true,
    imports: [CommonModule, ReactiveFormsModule],
    templateUrl: './books.component.html',
    styleUrl: './books.component.css'
})
export class BooksComponent implements OnInit {
    books: Book[] = [];
    errorMessage: string = '';
    isAdmin: boolean = false;
    addBookForm: FormGroup;
    isAddingBook: boolean = false;

    constructor(private bookService: BookService, private authService: AuthService, private fb: FormBuilder) {
        this.addBookForm = this.fb.group({
            title: ['', Validators.required],
            author: ['', Validators.required],
            publishedDate: ['', Validators.required]
        });
    }

    ngOnInit(): void {
        this.isAdmin = this.authService.isAdmin();
        this.getBooks();
    }

    getBooks() {
        this.bookService.getBooks().subscribe({
            next: (data) => {
                this.books = data;
            },
            error: (error) => {
                console.error('Error fetching books', error);
                this.errorMessage = 'Failed to load books. Please login again.';
            }
        });
    }

    toggleAddBookForm() {
        this.isAddingBook = !this.isAddingBook;
    }

    onSubmit() {
        if (this.addBookForm.valid) {
            const newBook: Book = {
                id: '00000000-0000-0000-0000-000000000000', // Server assigns ID
                ...this.addBookForm.value
            };

            this.bookService.addBook(newBook).subscribe({
                next: (book) => {
                    this.books.push(book);
                    this.isAddingBook = false;
                    this.addBookForm.reset();
                },
                error: (err) => console.error('Failed to add book', err)
            });
        }
    }

    onDelete(id: string): void {
        if (confirm('Are you sure you want to delete this book?')) {
            this.bookService.deleteBook(id).subscribe({
                next: () => {
                    this.books = this.books.filter(b => b.id !== id);
                },
                error: (err) => console.error('Failed to delete book', err)
            });
        }
    }

    onEdit(book: Book): void {
        console.log('Edit book', book);
        // Implement edit logic (e.g., open modal or navigate to edit page)
    }
}
