import { HttpClient } from '@angular/common/http';
import { inject, Injectable } from '@angular/core';

export interface UserResponse {
  id: number;
  name: string;
  email: string;
  role: number;
}

export interface UserUpdateRoleRequest {
  role: number;
}

export const userRoleLabels: Record<number, string> = {
  0: 'User',
  1: 'Technician',
  2: 'Admin',
};

@Injectable({
  providedIn: 'root',
})
export class User {
  private http = inject(HttpClient);
  private apiUrl = 'https://localhost:5001/api/Users';

  getUsers() {
    return this.http.get<UserResponse[]>(this.apiUrl);
  }

  updateUserRole(id: number, request: UserUpdateRoleRequest) {
    return this.http.put<UserResponse>(`${this.apiUrl}/${id}/role`, request);
  }

  deleteUser(id: number) {
    return this.http.delete(`${this.apiUrl}/${id}`);
  }

  


}