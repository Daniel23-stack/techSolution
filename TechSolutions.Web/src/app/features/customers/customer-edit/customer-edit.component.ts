import { Component, OnInit, signal } from '@angular/core';
import { CommonModule } from '@angular/common';
import { FormBuilder, FormGroup, ReactiveFormsModule, Validators } from '@angular/forms';
import { ActivatedRoute, Router, RouterLink } from '@angular/router';
import { CustomerService } from '../../../core/services/customer.service';
import { Customer, CustomerStatus } from '../../../shared/models/customer.model';

@Component({
  selector: 'app-customer-edit',
  standalone: true,
  imports: [CommonModule, ReactiveFormsModule, RouterLink],
  templateUrl: './customer-edit.component.html',
  styleUrl: './customer-edit.component.scss'
})
export class CustomerEditComponent implements OnInit {
  customerForm: FormGroup;
  customerId: string = '';
  isLoading = signal(false);
  isSaving = signal(false);
  errorMessage = signal<string | null>(null);

  CustomerStatus = CustomerStatus;

  constructor(
    private fb: FormBuilder,
    private customerService: CustomerService,
    private route: ActivatedRoute,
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

  ngOnInit(): void {
    this.customerId = this.route.snapshot.paramMap.get('id') || '';
    this.loadCustomer();
  }

  loadCustomer(): void {
    this.isLoading.set(true);
    this.customerService.getById(this.customerId).subscribe({
      next: (customer: Customer) => {
        this.customerForm.patchValue({
          name: customer.name,
          email: customer.email,
          phone: customer.phone || '',
          address: customer.address || '',
          dateOfBirth: customer.dateOfBirth ? new Date(customer.dateOfBirth).toISOString().split('T')[0] : '',
          company: customer.company || '',
          notes: customer.notes || '',
          status: customer.status
        });
        this.isLoading.set(false);
      },
      error: (error) => {
        this.errorMessage.set(error.error?.message || 'Failed to load customer');
        this.isLoading.set(false);
      }
    });
  }

  onSubmit(): void {
    if (this.customerForm.invalid) {
      this.customerForm.markAllAsTouched();
      return;
    }

    this.isSaving.set(true);
    this.errorMessage.set(null);

    const formValue = this.customerForm.value;
    if (formValue.dateOfBirth) {
      formValue.dateOfBirth = new Date(formValue.dateOfBirth);
    } else {
      delete formValue.dateOfBirth;
    }

    this.customerService.update(this.customerId, formValue).subscribe({
      next: () => {
        this.isSaving.set(false);
        this.router.navigate(['/customers', this.customerId]);
      },
      error: (error) => {
        this.isSaving.set(false);
        this.errorMessage.set(error.error?.message || 'Failed to update customer');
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

