import { HttpClient } from '@angular/common/http';
import { Injectable } from '@angular/core';
import { Employee } from '../Models/employee.model';

@Injectable({ providedIn: 'root' })
export class EmployeeService {

  baseUrl = 'http://localhost:5266/api/employee';

  constructor(private http: HttpClient) {}

  getEmployees(search = '', page = 1, size = 1000) {
    return this.http.get(`${this.baseUrl}/list?search=${search}&page=${page}&size=${size}`);
  }

  addEmployee(data: FormData | Employee) {
    return this.http.post(`${this.baseUrl}/add`, data);
  }

  updateEmployee(data: FormData | Employee) {
    return this.http.put(`${this.baseUrl}/update`, data);
  }

  deleteEmployee(id: number) {
    return this.http.delete(`${this.baseUrl}/delete/${id}`, {
      responseType: 'json'
    });
  }

  // ---------------- DROPDOWNS ----------------

  getCountries() {
    return this.http.get(`${this.baseUrl}/countries`);
  }

  getStates(countryId: number) {
    return this.http.get(`${this.baseUrl}/states/${countryId}`);
  }

  getCities(stateId: number) {
    return this.http.get(`${this.baseUrl}/cities/${stateId}`);
  }

  // ---------------- DUPLICATE CHECK ----------------

  checkDuplicate(data: any) {
    return this.http.post(`${this.baseUrl}/check-duplicate`, data);
  }
}