import { Component, OnInit } from '@angular/core';
import { EmployeeService } from '../../core/Services/employee.service';
import Swal from 'sweetalert2';

@Component({
  selector: 'app-employee-list',
  standalone: false,
  templateUrl: './employee-list.html',
  styleUrls: ['./employee-list.css'],
})
export class EmployeeList implements OnInit {
  allEmployees: any[] = [];
  employees: any[] = [];

  // UI STATE
  loading = false;
  errorMessage: string | null = null;
  successMessage: string | null = null;

  // PAGINATION
  page = 1;
  pageSize = 10;
  totalRecords = 0;

  // SEARCH + SORT
  searchTerm = '';
  sortBy = '';
  sortOrder: 'ASC' | 'DESC' = 'ASC';

  // LIST FILTERS
  countries: any[] = [];
  states: any[] = [];
  cities: any[] = [];
  selectedCountryId: number | null = null;
  selectedStateId: number | null = null;
  selectedCityId: number | null = null;

  // FORM
  showForm = false;
  selectedEmployee: any = null;

  constructor(private service: EmployeeService) {}

  ngOnInit(): void {
    this.loadEmployees();
    this.loadCountries();
  }

  // LOAD (NO GRID REQUEST)
  loadEmployees(): void {
    this.loading = true;
    this.errorMessage = null;

    this.service.getEmployees(this.searchTerm, 1, 1000).subscribe({
      next: (res: any) => {
        this.allEmployees = Array.isArray(res)
          ? res
          : Array.isArray(res?.data)
          ? res.data
          : res?.data || res || [];
        if (!this.allEmployees || this.allEmployees.length === 0) {
          console.warn('Employee list response shape:', res);
        }
        this.applyFilters();
        this.loading = false;
      },
      error: (err) => {
        console.error('Employee load failed:', err);
        this.errorMessage = 'Failed to load employees';
        this.loading = false;
      },
    });
  }

  // APPLY SEARCH + SORT + PAGINATION
  applyFilters(): void {
    let data = [...this.allEmployees];

    if (this.searchTerm) {
      const term = this.searchTerm.toLowerCase();
      data = data.filter(
        (emp) =>
          emp.firstName?.toLowerCase().includes(term) ||
          emp.lastName?.toLowerCase().includes(term) ||
          emp.emailAddress?.toLowerCase().includes(term) ||
          emp.countryName?.toLowerCase().includes(term) ||
          emp.stateName?.toLowerCase().includes(term) ||
          emp.cityName?.toLowerCase().includes(term) ||
          emp.panNumber?.toLowerCase().includes(term) ||
          emp.passportNumber?.toLowerCase().includes(term),
      );
    }

    if (this.selectedCountryId != null) {
      data = data.filter((emp) => String(emp.countryId) === String(this.selectedCountryId));
    }

    if (this.selectedStateId != null) {
      data = data.filter((emp) => String(emp.stateId) === String(this.selectedStateId));
    }

    if (this.selectedCityId != null) {
      data = data.filter((emp) => String(emp.cityId) === String(this.selectedCityId));
    }

    if (this.sortBy) {
      data.sort((a, b) => {
        let valA: any = a[this.sortBy];
        let valB: any = b[this.sortBy];

        if (this.sortBy === 'fullName') {
          valA = `${a.firstName ?? ''} ${a.lastName ?? ''}`.trim();
          valB = `${b.firstName ?? ''} ${b.lastName ?? ''}`.trim();
        }

        if (valA == null || valA === '') return -1;
        if (valB == null || valB === '') return 1;

        if (typeof valA === 'string') valA = valA.toLowerCase();
        if (typeof valB === 'string') valB = valB.toLowerCase();

        if (valA < valB) return this.sortOrder === 'ASC' ? -1 : 1;
        if (valA > valB) return this.sortOrder === 'ASC' ? 1 : -1;
        return 0;
      });
    }

    this.totalRecords = data.length;
    const start = (this.page - 1) * this.pageSize;
    this.employees = data.slice(start, start + this.pageSize);
  }

  // SEARCH
  onSearch(): void {
    this.page = 1;
    this.applyFilters();
  }

  // PAGE CHANGE
  onPageChange(page: number): void {
    this.page = page;
    this.applyFilters();
    window.scrollTo({ top: 0, behavior: 'smooth' });
  }

  onPageSizeChange(): void {
    this.page = 1;
    this.applyFilters();
  }

  getStartIndex(): number {
    if (this.totalRecords === 0) return 0;
    return (this.page - 1) * this.pageSize + 1;
  }

  getEndIndex(): number {
    if (this.totalRecords === 0) return 0;
    const end = this.page * this.pageSize;
    return end > this.totalRecords ? this.totalRecords : end;
  }

  // SORT
  onSort(field: string): void {
    if (this.sortBy === field) {
      this.sortOrder = this.sortOrder === 'ASC' ? 'DESC' : 'ASC';
    } else {
      this.sortBy = field;
      this.sortOrder = 'ASC';
    }

    this.page = 1;
    this.applyFilters();
  }

  getSortIcon(field: string): string {
    if (this.sortBy !== field) return 'bi-arrow-down-up';
    return this.sortOrder === 'ASC' ? 'bi-arrow-up' : 'bi-arrow-down';
  }

  // FORM
  openForm(): void {
    this.selectedEmployee = null;
    this.showForm = true;
  }

  edit(emp: any): void {
    this.selectedEmployee = emp;
    this.showForm = true;
  }

  closeForm(): void {
    this.showForm = false;
    this.selectedEmployee = null;
    this.loadEmployees();
  }

  handleSave(data: any) {
    console.log('EmployeeList.handleSave', data);
    this.loading = true;
    this.errorMessage = null;
    this.successMessage = null;

    const formData = new FormData();
    formData.append('Row_Id', data.row_Id?.toString() ?? '0');
    formData.append('FirstName', data.firstName ?? '');
    formData.append('LastName', data.lastName ?? '');
    formData.append('EmailAddress', data.emailAddress ?? '');
    formData.append('MobileNumber', data.mobileNumber ?? '');
    formData.append('PanNumber', data.panNumber ?? '');
    formData.append('PassportNumber', data.passportNumber ?? '');
    formData.append('CountryId', data.countryId?.toString() ?? '0');
    formData.append('StateId', data.stateId?.toString() ?? '0');
    formData.append('CityId', data.cityId?.toString() ?? '0');
    formData.append('Gender', data.gender?.toString() ?? '1');
    formData.append('IsActive', data.isActive?.toString() ?? 'false');
    formData.append('DateOfBirth', data.dateOfBirth ?? '');
    formData.append('DateOfJoinee', data.dateOfJoinee ?? '');
    formData.append('ProfileImage', data.profileImage ?? '');

    if (data.file) {
      formData.append('profileFile', data.file, data.file.name);
    }

    const request = Number(data.row_Id) > 0
      ? this.service.updateEmployee(formData)
      : this.service.addEmployee(formData);

    request.subscribe({
      next: (res: any) => {
        this.loading = false;
        this.successMessage = Number(data.row_Id) > 0
          ? 'Employee updated successfully.'
          : 'Employee added successfully.';
        this.closeForm();
      },
      error: (err) => {
        this.loading = false;
        this.errorMessage = err?.error?.message || 'Failed to save employee. Please try again.';
        console.error(err);
      },
    });
  }

  // FILTER DATA
  loadCountries(): void {
    this.service.getCountries().subscribe((res: any) => {
      this.countries = Array.isArray(res?.data) ? res.data : Array.isArray(res) ? res : [];
    });
  }

  loadStates(countryId: number): void {
    this.service.getStates(countryId).subscribe((res: any) => {
      this.states = Array.isArray(res?.data) ? res.data : Array.isArray(res) ? res : [];
    });
  }

  loadCities(stateId: number): void {
    this.service.getCities(stateId).subscribe((res: any) => {
      this.cities = Array.isArray(res?.data) ? res.data : Array.isArray(res) ? res : [];
    });
  }

  private getSelectedValue(selection: any): number | null {
    if (selection == null) {
      return null;
    }
    if (typeof selection === 'object' && selection.hasOwnProperty('value')) {
      return selection.value ?? null;
    }
    return Number(selection) || null;
  }

  onCountryFilterChange(selection: any): void {
    const countryId = this.getSelectedValue(selection);
    this.selectedCountryId = countryId;
    this.selectedStateId = null;
    this.selectedCityId = null;
    this.states = [];
    this.cities = [];

    if (countryId != null) {
      this.loadStates(countryId);
    }

    this.page = 1;
    this.applyFilters();
  }

  onStateFilterChange(selection: any): void {
    const stateId = this.getSelectedValue(selection);
    this.selectedStateId = stateId;
    this.selectedCityId = null;
    this.cities = [];

    if (stateId != null) {
      this.loadCities(stateId);
    }

    this.page = 1;
    this.applyFilters();
  }

  onCityFilterChange(selection: any): void {
    this.selectedCityId = this.getSelectedValue(selection);
    this.page = 1;
    this.applyFilters();
  }

  clearFilters(): void {
    this.selectedCountryId = null;
    this.selectedStateId = null;
    this.selectedCityId = null;
    this.states = [];
    this.cities = [];
    this.page = 1;
    this.applyFilters();
  }

  // DELETE
  delete(id: number): void {
    if (!id || id === 0) {
      console.error('Invalid ID:', id);
      return;
    }

    Swal.fire({
      title: 'Are you sure?',
      text: 'This will soft delete the employee!',
      icon: 'warning',
      showCancelButton: true,
      confirmButtonText: 'Yes, delete it!',
      cancelButtonText: 'Cancel',
    }).then((result) => {
      if (result.isConfirmed) {
        this.loading = true;
        this.errorMessage = null;
        this.successMessage = null;

        this.service.deleteEmployee(id).subscribe({
          next: (res: any) => {
            this.loading = false;
            if (res.status === 1) {
              Swal.fire('Deleted!', res.message, 'success');
              this.loadEmployees();
            } else {
              Swal.fire('Error', res.message, 'error');
            }
          },
          error: (err) => {
            this.loading = false;
            console.error(err);
            Swal.fire('Error', 'Something went wrong while deleting', 'error');
          },
        });
      }
    });
  }

  // CLEAR MESSAGES
  clearMessages(): void {
    this.errorMessage = null;
    this.successMessage = null;
  }

  trackByEmployee(index: number, emp: any): number {
    return emp?.row_Id ?? index;
  }
}
