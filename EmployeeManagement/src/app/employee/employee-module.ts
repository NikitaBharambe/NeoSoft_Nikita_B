import { NgModule } from '@angular/core';
import { CommonModule } from '@angular/common';
import { FormsModule } from '@angular/forms';
import { EmployeeRoutingModule } from './employee-routing-module';
import { EmployeeForm } from './employee-form/employee-form';
import { EmployeeList } from './employee-list/employee-list';
import { NgbPaginationModule } from '@ng-bootstrap/ng-bootstrap';
import { NgSelectModule } from '@ng-select/ng-select';
import { ReactiveFormsModule } from '@angular/forms';

@NgModule({
  declarations: [
    EmployeeList,
    EmployeeForm
  ],
  imports: [
    CommonModule,
    EmployeeRoutingModule,
    FormsModule,
    NgbPaginationModule,
    NgSelectModule,
    ReactiveFormsModule
  ]
})
export class EmployeeModule { }
