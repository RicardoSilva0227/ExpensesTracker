import { HttpErrorResponse, HttpInterceptorFn } from '@angular/common/http';
import { inject } from '@angular/core';
import { MatSnackBar } from '@angular/material/snack-bar';
import { catchError, throwError } from 'rxjs';

interface ProblemLike {
  title?: string | null;
  detail?: string | null;
  errors?: Record<string, string[]>;
}

function isProblem(value: unknown): value is ProblemLike {
  return typeof value === 'object' && value !== null && ('title' in value || 'detail' in value || 'errors' in value);
}

/** Some calls use responseType 'text', so the error body may arrive as a JSON string. */
function parseBody(body: unknown): unknown {
  if (typeof body !== 'string') return body;
  try {
    return JSON.parse(body);
  } catch {
    return body;
  }
}

/** Turns an API error (ProblemDetails or ValidationProblemDetails) into one readable sentence. */
export function problemMessage(error: HttpErrorResponse): string {
  if (error.status === 0) return 'Cannot reach the API. Is it running?';

  const body = parseBody(error.error);
  if (isProblem(body)) {
    const firstValidationError = body.errors ? Object.values(body.errors).flat()[0] : undefined;
    const message = firstValidationError ?? body.detail ?? body.title;
    if (message) return message;
  }
  if (typeof body === 'string' && body.trim()) return body;
  return `Request failed (${error.status}).`;
}

/** Shows one snackbar message for any failed API call, then lets the error continue. */
export const errorInterceptor: HttpInterceptorFn = (req, next) => {
  const snackBar = inject(MatSnackBar);
  return next(req).pipe(
    catchError((error: unknown) => {
      if (error instanceof HttpErrorResponse) {
        snackBar.open(problemMessage(error), 'Close', { duration: 6000 });
      }
      return throwError(() => error);
    }),
  );
};
