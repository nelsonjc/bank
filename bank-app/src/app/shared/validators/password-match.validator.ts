import { AbstractControl, ValidationErrors, FormGroup } from '@angular/forms';

export function passwordMatchValidator(control: AbstractControl): ValidationErrors | null {
  const form = control as FormGroup;
  const password = form.get('password')?.value;
  const repeatPassword = form.get('repeatPassword')?.value;

  if (password && repeatPassword && password !== repeatPassword) {
    return { mismatch: true };
  }
  return null;
}
