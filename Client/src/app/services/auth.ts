import { HttpClient } from '@angular/common/http';
import { Injectable } from '@angular/core';
import { jwtDecode } from 'jwt-decode';
import { Observable } from 'rxjs';

export interface UserInputDTO {
  username: string;
  password: string;
}

@Injectable({
  providedIn: 'root',
})
export class AuthService {
  private apiUrl = 'https://localhost:7001/api/Auth'; // Adjust port if necessary

  constructor(private http: HttpClient) { }

  login(credentials: UserInputDTO): Observable<any> {
    return this.http.post(`${this.apiUrl}/login`, credentials);
  }

  register(credentials: UserInputDTO): Observable<any> {
    return this.http.post(`${this.apiUrl}/register`, credentials);
  }

  getUserRole(): string | null {
    const token = localStorage.getItem('token');
    if (!token) return null;
    try {
      const decoded: any = jwtDecode(token);
      console.log(decoded);
      return decoded['http://schemas.microsoft.com/ws/2008/06/identity/claims/role'] || decoded.role || null;
    } catch (e) {
      return null;
    }
  }

  isAdmin(): boolean {
    const role = this.getUserRole();
    return role === 'Admin';
  }
}
