import { Component, signal } from '@angular/core';
import { CommonModule } from '@angular/common';
import { FormBuilder, FormGroup, ReactiveFormsModule, Validators } from '@angular/forms';
import { Router, RouterLink } from '@angular/router';
import { CustomerService } from '../../../core/services/customer.service';
import { CustomerStatus } from '../../../shared/models/customer.model';

@Component({
  selector: 'app-customer-create',
  standalone: true,
  imports: [CommonModule, ReactiveFormsModule, RouterLink],
  templateUrl: './customer-create.component.html',
  styleUrl: './customer-create.component.scss'
})
export class CustomerCreateComponent {
  customerForm: FormGroup;
  isLoading = signal(false);
  errorMessage = signal<string | null>(null);

  CustomerStatus = CustomerStatus;

  constructor(
    private fb: FormBuilder,
    private customerService: CustomerService,
    private router: Router
  ) {
    this.customerForm = this.fb.group({
      name: ['', [Validators.required, Validators.maxLength(100)]],
      email: ['', [Validators.required, Validators.email, Validators.maxLength(255)]],
      phone: ['', [Validators.maxLength(20)]],
      address: ['', [Validators.maxLength(500)]],
      dateOfBirth: [''],
      company: ['', [Validators.maxLength(100)]],
      notes: ['', [Validators.maxLength(1000)]],
      status: [CustomerStatus.Active, [Validators.required]]
    });
  }

  onSubmit(): void {
    if (this.customerForm.invalid) {
      this.customerForm.markAllAsTouched();
      return;
    }

    this.isLoading.set(true);
    this.errorMessage.set(null);

    const formValue = this.customerForm.value;
    if (formValue.dateOfBirth) {
      formValue.dateOfBirth = new Date(formValue.dateOfBirth);
    } else {
      delete formValue.dateOfBirth;
    }

    this.customerService.create(formValue).subscribe({
      next: (customer) => {
        this.isLoading.set(false);
        this.router.navigate(['/customers', customer.id]);
      },
      error: (error) => {
        this.isLoading.set(false);
        this.errorMessage.set(error.error?.message || 'Failed to create customer');
      }
    });
  }

  get name() { return this.customerForm.get('name'); }
  get email() { return this.customerForm.get('email'); }
  get phone() { return this.customerForm.get('phone'); }
  get address() { return this.customerForm.get('address'); }
  get dateOfBirth() { return this.customerForm.get('dateOfBirth'); }
  get company() { return this.customerForm.get('company'); }
  get notes() { return this.customerForm.get('notes'); }
  get status() { return this.customerForm.get('status'); }
}

