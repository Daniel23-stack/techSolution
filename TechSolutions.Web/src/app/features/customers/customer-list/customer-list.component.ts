import { Component, OnInit, signal } from '@angular/core';
import { CommonModule } from '@angular/common';
import { RouterLink } from '@angular/router';
import { FormsModule } from '@angular/forms';
import { CustomerService } from '../../../core/services/customer.service';
import { Customer, CustomerStatus, PaginatedResult } from '../../../shared/models/customer.model';

@Component({
  selector: 'app-customer-list',
  standalone: true,
  imports: [CommonModule, RouterLink, FormsModule],
  templateUrl: './customer-list.component.html',
  styleUrl: './customer-list.component.scss'
})
export class CustomerListComponent implements OnInit {
  customers = signal<Customer[]>([]);
  isLoading = signal(false);
  errorMessage = signal<string | null>(null);
  
  pageNumber = signal(1);
  pageSize = signal(10);
  totalPages = signal(0);
  totalCount = signal(0);
  searchTerm = '';

  CustomerStatus = CustomerStatus;

  constructor(private customerService: CustomerService) {}

  ngOnInit(): void {
    this.loadCustomers();
  }

  loadCustomers(): void {
    this.isLoading.set(true);
    this.errorMessage.set(null);

    this.customerService.getAll(this.pageNumber(), this.pageSize(), this.searchTerm || undefined).subscribe({
      next: (result: PaginatedResult<Customer>) => {
        this.customers.set(result.items);
        this.totalPages.set(result.totalPages);
        this.totalCount.set(result.totalCount);
        this.isLoading.set(false);
      },
      error: (error) => {
        this.errorMessage.set(error.error?.message || 'Failed to load customers');
        this.isLoading.set(false);
      }
    });
  }

  onSearch(): void {
    this.pageNumber.set(1);
    this.loadCustomers();
  }

  onPageChange(page: number): void {
    this.pageNumber.set(page);
    this.loadCustomers();
  }

  deleteCustomer(id: string): void {
    if (confirm('Are you sure you want to delete this customer?')) {
      this.customerService.delete(id).subscribe({
        next: () => {
          this.loadCustomers();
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

