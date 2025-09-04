import { Component, OnInit } from '@angular/core';
import { CommonModule } from '@angular/common';
import { FormsModule } from '@angular/forms';
import { HttpClient } from '@angular/common/http';

@Component({
  standalone: true,
  selector: 'app-admin-users',
  imports: [CommonModule, FormsModule],
  template: `
  <section>
    <div class="page-header"><h2>Users</h2></div>
    <div class="card"><div class="card-body">
      <table class="table">
        <thead><tr><th>Name</th><th>Email</th><th>Roles</th><th style="width:260px">Assign Roles</th></tr></thead>
        <tbody>
          <tr *ngFor="let u of users">
            <td>{{ u.name }}</td>
            <td>{{ u.email }}</td>
            <td>
              <span class="badge" *ngFor="let r of u.roles" style="margin-right:6px">{{ r }}</span>
            </td>
            <td>
              <div style="display:flex; gap:8px; align-items:center">
                <select multiple [(ngModel)]="u._newRoles" class="form-control" style="height:38px;min-width:160px">
                  <option *ngFor="let r of roles" [value]="r.id">{{ r.name }}</option>
                </select>
                <button class="btn btn-primary" (click)="assign(u)">Save</button>
              </div>
            </td>
          </tr>
        </tbody>
      </table>
    </div></div>
  </section>
  `
})
export class AdminUsersComponent implements OnInit {
  users: any[] = [];
  roles: any[] = [];
  api = 'http://localhost:7000/api';

  constructor(private http: HttpClient) {}

  ngOnInit(): void {
    this.load();
  }

  load() {
    this.http.get<any>(`${this.api}/users?page=1&pageSize=50`).subscribe(r => this.users = r.items);
    this.http.get<any[]>(`${this.api}/users/roles`).subscribe(r => this.roles = r);
  }

  assign(u: any) {
    const body = { roleIds: (u._newRoles || []) }; 
    this.http.post(`${this.api}/users/${u.id}/assign-roles`, body).subscribe(() => this.load());
  }
}
