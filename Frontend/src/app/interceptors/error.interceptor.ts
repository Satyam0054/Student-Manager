import { HttpInterceptorFn, HttpErrorResponse } from '@angular/common/http';
import { inject } from '@angular/core';
import { Router } from '@angular/router';
import { catchError, throwError } from 'rxjs';

export const errorInterceptor: HttpInterceptorFn = (req, next) => {
  const router = inject(Router);

  return next(req).pipe(
    catchError((error: HttpErrorResponse) => {
      
     
      // If it's a Login 400/401 (Invalid Credentials), let the Login Component handle the UI.
      // But if Login fails with 500 (Server Error), we  want to catch it here.
      if (req.url.includes('/login') && (error.status === 400 || error.status === 401)) {
        return throwError(() => error);
      }

      //  DEFINE ERROR MESSAGE CONTAINER
      let errorMessage = '';

      
      switch (error.status) {
        
        // --- CLIENT SIDE ERRORS ---

        case 400: // Bad Request (Validation failed)
          // .NET often returns validation errors in an "errors" object
          if (error.error?.errors) {
            // Extract all validation messages into one string
            const modelStateErrors = [];
            for (const key in error.error.errors) {
              if (error.error.errors[key]) {
                modelStateErrors.push(error.error.errors[key]);
              }
            }
            errorMessage = modelStateErrors.flat().join('\n');
          } else {
            // Fallback for generic 400 messages
            errorMessage = error.error?.message || error.error?.title || 'Invalid input data.';
          }
          alert(`Validation Error:\n${errorMessage}`);
          break;

        case 401: // Unauthorized (Token expired or missing)
          // Only alert if we aren't already on the login page to avoid loops
          if (!router.url.includes('/login')) {
            alert('Your session has expired. Please login again.');
            localStorage.removeItem('user'); // Clear data
            router.navigate(['/login']);
          }
          break;

        case 403: // Forbidden (Role mismatch)
          // User is logged in, but doesn't have permission (e.g., Student trying to access Faculty data)
          alert('Access Denied: You do not have permission to view this resource.');
          router.navigate(['/access-denied']); // Ideally, create this component later
          break;

        case 404: // Not Found
          alert('Error 404: The requested resource was not found.');
          break;

        case 409: // Conflict
          errorMessage = error.error?.message || 'Conflict: This record already exists.';
          alert(errorMessage);
          break;

        case 415: // Unsupported Media Type
          alert('Error: Unsupported file format or media type.');
          break;

        case 422: // Unprocessable Entity (Alternative Validation Error)
          errorMessage = error.error?.message || 'Validation failed. Please check your data.';
          alert(errorMessage);
          break;
        
        case 429: // Too Many Requests
          alert('You are sending too many requests. Please wait a moment and try again.');
          break;

        // --- SERVER SIDE ERRORS ---

        case 500: // Internal Server Error
          // This is a bug in the backend code
          console.error('Server Error Details:', error.error);
          alert('System Error: Something went wrong on the server. Please contact support.');
          break;

        case 502: // Bad Gateway
        case 503: // Service Unavailable (Server is down for maintenance or overloaded)
          alert('Service Unavailable: The server is temporarily down. Please try again later.');
          break;

        case 0: // Network Error (Client offline or Server completely unreachable)
          alert('Network Error: Cannot connect to the server. Please check your internet connection.');
          break;

        default:
          // Catch-all for weird status codes
          console.error('An unexpected error occurred:', error);
          alert(`Unexpected Error (${error.status}): ${error.statusText || 'Unknown error'}`);
          break;
      }

      // RE-THROW
      // We re-throw the error so the Component that called .subscribe() 
      // can still turn off its loading spinner (isLoading = false).
      return throwError(() => error);
    })
  );
};