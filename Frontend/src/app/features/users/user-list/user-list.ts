import { Component, inject, OnInit, signal } from '@angular/core';
import { FormsModule } from '@angular/forms';
import { RouterLink } from '@angular/router';
import { User, UserResponse, userRoleLabels } from '../user.service';

@Component({
  selector: 'app-user-list',
  imports: [FormsModule, RouterLink],
  templateUrl: './user-list.html',
  styleUrl: './user-list.css',
})
export class UserList implements OnInit {
  private userService = inject(User);

  users = signal<UserResponse[]>([]);
  errorMessage = signal('');
  isLoading = signal(true);
  roleLabels = userRoleLabels;
  selectedRoles: Record<number, number> = {};

  ngOnInit(): void {
    this.loadUsers();
  }

  loadUsers() {
  this.isLoading.set(true);

  this.userService.getUsers().subscribe({
    next: response => {
      this.users.set(response);

      this.selectedRoles = {};
      for (const user of response) {
        this.selectedRoles[user.id] = user.role;
      }

      this.errorMessage.set('');
      this.isLoading.set(false);
    },
    error: () => {
      this.errorMessage.set('Could not load users.');
      this.isLoading.set(false);
    },
  });
}

updateRole(user: UserResponse) {
  this.userService.updateUserRole(user.id, {
    role: Number(this.selectedRoles[user.id]),
  }).subscribe({
    next: updatedUser => {
      this.users.update(users =>
        users.map(existingUser =>
          existingUser.id === updatedUser.id ? updatedUser : existingUser
        )
      );

      this.selectedRoles[updatedUser.id] = updatedUser.role;
      this.errorMessage.set('');
    },
    error: () => {
      this.errorMessage.set('Could not update user role.');
      this.selectedRoles[user.id] = user.role;
    },
  });
}
  

  deleteUser(id: number) {
    this.userService.deleteUser(id).subscribe({
      next: () => {
        this.users.update(users => users.filter(user => user.id !== id));
        this.errorMessage.set('');
      },
      error: () => {
        this.errorMessage.set('Could not delete user.');
      },
    });
  }
}