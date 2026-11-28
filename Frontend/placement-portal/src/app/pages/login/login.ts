import { Component, ChangeDetectorRef } from '@angular/core';
import { FormsModule } from '@angular/forms';
import { RouterLink, Router } from '@angular/router';
import { AuthService } from '../../core/services/auth';

@Component({
  selector: 'app-login',
  imports: [FormsModule, RouterLink],
  templateUrl: './login.html',
  styleUrl: './login.css',
})
export class Login {

  email = '';
  password = '';

  error = '';
  loading = false;

  constructor(
    private authService: AuthService,
    private router: Router,
    private cdr: ChangeDetectorRef
  ) { }

  onLogin(): void {
    this.error = '';
    this.loading = true;
    this.cdr.detectChanges();

    const data = {
      email: this.email,
      password: this.password
    };

    this.authService.login(data).subscribe({
      next: (response) => {
        console.log('LOGIN SUCCESS:', response);

        localStorage.setItem('token', response.token);
        localStorage.setItem('name', response.name);
        localStorage.setItem('email', response.email);
        localStorage.setItem('roles', JSON.stringify(response.roles));

        this.loading = false;
        this.cdr.detectChanges();

        this.router.navigate(['/dashboard']);
      },
      error: (err) => {
        console.error('LOGIN ERROR:', err);

        this.error = typeof err.error === 'string'
          ? err.error
          : 'Invalid email or password.';

        this.loading = false;
        this.cdr.detectChanges();
      }
    });
  }
}
