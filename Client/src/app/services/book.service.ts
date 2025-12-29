import { Injectable } from '@angular/core';
import { HttpClient, HttpHeaders } from '@angular/common/http';
import { Observable } from 'rxjs';
import { Book } from '../models/book.model';

@Injectable({
    providedIn: 'root'
})
export class BookService {
    private apiUrl = 'https://localhost:7001/api/Books';

    constructor(private http: HttpClient) { }

    getBooks(): Observable<Book[]> {
        return this.http.get<Book[]>(this.apiUrl);
    }

    getBooksObservable(): Observable<Book[]> {
        return this.http.get<Book[]>(this.apiUrl);
    }

    addBook(book: Book): Observable<Book> {
        return this.http.post<Book>(this.apiUrl, book);
    }


    updateBook(book: Book): Observable<Book> {
        return this.http.put<Book>(`${this.apiUrl}/${book.id}`, book);
    }

    deleteBook(id: string): Observable<void> {
        return this.http.delete<void>(`${this.apiUrl}/${id}`);
    }
}
