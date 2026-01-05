import { inject } from '@angular/core';
import { Router, CanActivateFn } from '@angular/router';
import { AuthService } from '../services/auth.service';

export const authGuard: CanActivateFn = (route, state) => {
  const authService = inject(AuthService);
  const router = inject(Router);

  if (authService.isLoggedIn()) {
    const requiredRoles = route.data['roles'] as Array<string>;

    if (requiredRoles && requiredRoles.length > 0) {
      const userRole = authService.getUserRole();

      // Check if user has one of the required roles
      if (!requiredRoles.includes(userRole)) {
        // CHANGED: Redirect to the specific error page instead of home
        router.navigate(['/access-denied']);
        return false;
      }
    }

    return true;
  }

  // Not logged in? Redirect to login
  router.navigate(['/login']);
  return false;
};