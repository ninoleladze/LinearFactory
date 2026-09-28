import { HttpInterceptorFn, HttpRequest, HttpHandlerFn, HttpErrorResponse } from '@angular/common/http';
import { catchError, throwError } from 'rxjs';

export const errorInterceptor: HttpInterceptorFn = (req: HttpRequest<unknown>, next: HttpHandlerFn) => {
  return next(req).pipe(
    catchError((error: HttpErrorResponse) => {
      const message: string =
        (error.error as { message?: string })?.message ??
        error.statusText ??
        'An unexpected error occurred';
      return throwError(() => new Error(message));
    })
  );
};
