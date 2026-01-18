import { Component, OnInit, signal } from '@angular/core';
import { CommonModule, DatePipe } from '@angular/common';
import { ActivatedRoute, Router, RouterLink } from '@angular/router';
import { CustomerService } from '../../../core/services/customer.service';
import { Customer, CustomerStatus } from '../../../shared/models/customer.model';

@Component({
  selector: 'app-customer-details',
  standalone: true,
  imports: [CommonModule, RouterLink, DatePipe],
  templateUrl: './customer-details.component.html',
  styleUrl: './customer-details.component.scss'
})
export class CustomerDetailsComponent implements OnInit {
  customer = signal<Customer | null>(null);
  isLoading = signal(false);
  errorMessage = signal<string | null>(null);

  CustomerStatus = CustomerStatus;

  constructor(
    private customerService: CustomerService,
    private route: ActivatedRoute,
    private router: Router
  ) {}

  ngOnInit(): void {
    const id = this.route.snapshot.paramMap.get('id');
    if (id) {
      this.loadCustomer(id);
    }
  }

  loadCustomer(id: string): void {
    this.isLoading.set(true);
    this.customerService.getById(id).subscribe({
      next: (customer) => {
        this.customer.set(customer);
        this.isLoading.set(false);
      },
      error: (error) => {
        this.errorMessage.set(error.error?.message || 'Failed to load customer');
        this.isLoading.set(false);
      }
    });
  }

  deleteCustomer(): void {
    const customer = this.customer();
    if (customer && confirm('Are you sure you want to delete this customer?')) {
      this.customerService.delete(customer.id).subscribe({
        next: () => {
          this.router.navigate(['/customers']);
        },
        error: (error) => {
          this.errorMessage.set(error.error?.message || 'Failed to delete customer');
        }
      });
    }
  }

  getStatusClass(status: CustomerStatus): string {
    return status === CustomerStatus.Active ? 'status-active' : 'status-inactive';
  }

  getStatusText(status: CustomerStatus): string {
    return status === CustomerStatus.Active ? 'Active' : 'Inactive';
  }
}

