import { HttpClient } from '@angular/common/http';
import { inject, Injectable } from '@angular/core';
import { tap } from 'rxjs';

interface LoginRequest {
  email: string;
  password: string;
}

interface LoginResponse {
  id: number;
  name: string;
  email: string;
  role: string;
  token: string;
}

interface RegisterRequest {
  name: string;
  email: string;
  password: string;
}

@Injectable({
  providedIn: 'root',
})
export class Auth {
  private http = inject(HttpClient);
  private apiUrl = 'https://localhost:5001/api/Auth';
  private tokenKey = 'ticket_api_token';
  private roleKey ="ticket_api_role";
  private userIdKey = 'ticket_api_user_id';

  login(request: LoginRequest) {
    return this.http.post<LoginResponse>(`${this.apiUrl}/login`, request).pipe(
      tap(response => {
        localStorage.setItem(this.tokenKey, response.token);
        localStorage.setItem(this.roleKey,response.role)
        localStorage.setItem(this.userIdKey, String(response.id));
      })
    );
  }

  

  register(request: RegisterRequest) {
    return this.http.post(`${this.apiUrl}/register`, request);
  }

  logout() {
    localStorage.removeItem(this.tokenKey);
    localStorage.removeItem(this.roleKey);
    localStorage.removeItem(this.userIdKey);
  }

  getUserId() {
  return Number(localStorage.getItem(this.userIdKey));
}

  getToken() {
    return localStorage.getItem(this.tokenKey);
  }

  isLoggedIn() {
    return !!this.getToken();
  }

  getRole() {
  return localStorage.getItem(this.roleKey);
}

isAdmin() {
  return this.getRole() === '2'; // User.Role.Admin from backend enum where Admin == 2
}

isTech() {
  return this.getRole() === '1'; // User.Role.Tech from backend enum where tech == 1
}

isUser(){
  return this.getRole()==='0';// // User.Role.User from backend where enum User == 0
}
}