export interface Customer {
  id: string;
  name: string;
  email: string;
  phone?: string;
  address?: string;
  dateOfBirth?: Date;
  company?: string;
  notes?: string;
  status: CustomerStatus;
  createdAt: Date;
  updatedAt?: Date;
  createdBy?: string;
  updatedBy?: string;
}

export enum CustomerStatus {
  Active = 0,
  Inactive = 1
}

export interface CreateCustomerDto {
  name: string;
  email: string;
  phone?: string;
  address?: string;
  dateOfBirth?: Date;
  company?: string;
  notes?: string;
  status: CustomerStatus;
}

export interface UpdateCustomerDto {
  name: string;
  email: string;
  phone?: string;
  address?: string;
  dateOfBirth?: Date;
  company?: string;
  notes?: string;
  status: CustomerStatus;
}

export interface PaginatedResult<T> {
  items: T[];
  pageNumber: number;
  pageSize: number;
  totalCount: number;
  totalPages: number;
  hasPreviousPage: boolean;
  hasNextPage: boolean;
}

