import { Component, ChangeDetectorRef } from '@angular/core';
import { FormsModule } from '@angular/forms';
import { RouterLink, Router } from '@angular/router';
import { AuthService } from '../../core/services/auth';
import { finalize } from 'rxjs';

@Component({
  selector: 'app-register',
  imports: [FormsModule, RouterLink],
  templateUrl: './register.html',
  styleUrl: './register.css',
})
export class Register {

  fullName = '';
  email = '';
  password = '';
  role = 'Student';

  error = '';
  success = '';
  loading = false;

  constructor(
    private authService: AuthService,
    private router: Router,
    private cdr: ChangeDetectorRef
  ) { }

  onRegister(): void {
    this.error = '';
    this.success = '';
    this.loading = true;
    this.cdr.detectChanges();

    const data = {
      fullName: this.fullName,
      email: this.email,
      password: this.password,
      role: this.role
    };

    this.authService.register(data)
      .pipe(
        finalize(() => {
          this.loading = false;
          this.cdr.detectChanges();
        })
      )
      .subscribe({
        next: (response) => {
          console.log('REGISTRATION SUCCESS:', response);
          this.success = response.message || 'Registration successful.';
          this.cdr.detectChanges();
        },

        error: (err) => {
          console.error('REGISTRATION ERROR:', err);

          if (typeof err.error === 'string') {
            this.error = err.error;
          }
          else if (Array.isArray(err.error)) {
            this.error = err.error
              .map((e: any) => e.description || e.code)
              .join(', ');
          }
          else if (err.error?.errors) {
            this.error = Object.values(err.error.errors)
              .flat()
              .join(', ');
          }
          else {
            this.error = 'Registration failed. Please try again.';
          }

          this.cdr.detectChanges();
        }
      });
  }
}
