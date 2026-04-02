import { Component, EventEmitter, Input, OnChanges, OnInit, Output, SimpleChanges } from '@angular/core';
import { AbstractControl, FormBuilder, FormGroup, ValidationErrors, ValidatorFn, Validators } from '@angular/forms';
import { EmployeeService } from '../../core/Services/employee.service';

@Component({
  selector: 'app-employee-form',
  standalone: false,
  templateUrl: './employee-form.html',
  styleUrls: ['./employee-form.css'],
})
export class EmployeeForm implements OnInit, OnChanges {
  @Input() employee: any;
  @Input() serverErrorMessage: string | null = null;
  @Output() save = new EventEmitter<any>();
  @Output() close = new EventEmitter<void>();

  form!: FormGroup;
  countries: any[] = [];
  states: any[] = [];
  cities: any[] = [];
  selectedFile?: File;
  imagePreview?: string;
  submitted = false;

  constructor(private fb: FormBuilder, private service: EmployeeService) {}

  ngOnInit(): void {
    this.initForm();
    this.loadCountries();
    this.subscribeDropdownChanges();

    if (this.employee) {
      this.patchEmployee(this.employee);
    }
  }

  ngOnChanges(changes: SimpleChanges): void {
    const employeeChange = changes['employee'];
    if (employeeChange && !employeeChange.firstChange) {
      const employee = employeeChange.currentValue;
      if (employee) {
        this.patchEmployee(employee);
      } else {
        this.initForm();
        this.selectedFile = undefined;
        this.imagePreview = undefined;
      }
    }
  }

  onSubmit() {
    this.submitted = true;
    this.serverErrorMessage = null;
    console.log('EmployeeForm.onSubmit', this.form.valid, this.form.getRawValue());

    if (this.form.invalid) {
      this.form.markAllAsTouched();
      return;
    }

    this.save.emit({ ...this.form.getRawValue(), file: this.selectedFile });
  }

  onClose() {
    this.close.emit();
  }
  
  initForm() {
    this.form = this.fb.group({
      row_Id: [0],
      firstName: ['', Validators.required],
      lastName: [''],
      emailAddress: ['', [Validators.required, Validators.email]],
      mobileNumber: ['', [Validators.required, Validators.pattern('^[0-9]{7,15}$')]],
      panNumber: ['', [Validators.required, Validators.pattern('^[A-Z]{5}[0-9]{4}[A-Z]{1}$')]],
      passportNumber: ['', [Validators.required, Validators.pattern('^[A-Z][0-9]{7}$')]],
      countryId: [null, Validators.required],
      stateId: [null, Validators.required],
      cityId: [null, Validators.required],
      gender: [1, Validators.required],
      isActive: [true],
      dateOfBirth: ['', [Validators.required, this.dateLessThanTodayValidator(true)]],
      dateOfJoinee: ['', [this.dateLessThanTodayValidator(false), this.joiningDateValidator()]],
      profileImage: ['']
    });


    this.form.get('countryId')?.valueChanges.subscribe(() => {
      this.setMobileValidator();
    });

    this.form.get('dateOfBirth')?.valueChanges.subscribe(() => {
      this.form.get('dateOfJoinee')?.updateValueAndValidity({ onlySelf: true });
    });

    this.setMobileValidator();
  }

  get f() {
    return this.form.controls;
  }

  patchEmployee(emp: any) {
    this.form.patchValue({
      row_Id: emp.row_Id ?? 0,
      firstName: emp.firstName ?? '',
      lastName: emp.lastName ?? '',
      emailAddress: emp.emailAddress ?? '',
      mobileNumber: emp.mobileNumber ?? '',
      panNumber: emp.panNumber ?? '',
      passportNumber: emp.passportNumber ?? '',
      countryId: emp.countryId ?? null,
      stateId: emp.stateId ?? null,
      cityId: emp.cityId ?? null,
      gender: emp.gender ?? 1,
      isActive: emp.isActive ?? true,
      dateOfBirth: emp.dateOfBirth ? this.formatDate(emp.dateOfBirth) : '',
      dateOfJoinee: emp.dateOfJoinee ? this.formatDate(emp.dateOfJoinee) : '',
      profileImage: emp.profileImage ?? ''
    });

    if (emp.countryId) {
      this.loadStates(emp.countryId);
    }

    if (emp.stateId) {
      this.loadCities(emp.stateId);
    }

    const imageSource = emp.profileImageUrl || emp.profileImage;
    if (imageSource) {
      this.imagePreview = imageSource.startsWith('http')
        ? imageSource
        : `/Uploads/Employee/${imageSource}`;
    }
  }

  onFileSelected(event: any) {
    const file = event.target.files?.[0];
    if (!file) {
      return;
    }

    this.selectedFile = file;
    this.form.patchValue({ profileImage: file.name });

    const reader = new FileReader();
    reader.onload = () => {
      this.imagePreview = reader.result as string;
    };
    reader.readAsDataURL(file);
  }

  onPanInput(event: Event): void {
    const input = event.target as HTMLInputElement;
    const transformed = input.value.replace(/[A-Za-z]/g, (value) => value.toUpperCase());
    if (transformed !== input.value) {
      this.form.get('panNumber')?.setValue(transformed, { emitEvent: false });
    }
  }

  onPassportInput(event: Event): void {
    const input = event.target as HTMLInputElement;
    const transformed = input.value.replace(/[A-Za-z]/g, (value) => value.toUpperCase());
    if (transformed !== input.value) {
      this.form.get('passportNumber')?.setValue(transformed, { emitEvent: false });
    }
  }

  formatDate(value: string | Date) {
    const date = new Date(value);
    if (isNaN(date.getTime())) {
      return '';
    }
    return date.toISOString().slice(0, 10);
  }

  dateLessThanTodayValidator(required = false): ValidatorFn {
    return (control: AbstractControl): ValidationErrors | null => {
      const value = control.value;
      if (!value) {
        return required ? { required: true } : null;
      }

      const selectedDate = new Date(value);
      if (isNaN(selectedDate.getTime())) {
        return { dateInFuture: true };
      }

      const today = new Date();
      today.setHours(0, 0, 0, 0);
      selectedDate.setHours(0, 0, 0, 0);

      return selectedDate < today ? null : { dateInFuture: true };
    };
  }

  // =========================
  // LOAD DATA
  // =========================

  subscribeDropdownChanges(): void {
    this.form.get('countryId')?.valueChanges.subscribe((countryId) => {
      this.form.patchValue({ stateId: null, cityId: null });
      this.states = [];
      this.cities = [];

      if (countryId != null && countryId !== '') {
        this.loadStates(countryId);
      }
    });

    this.form.get('stateId')?.valueChanges.subscribe((stateId) => {
      this.form.patchValue({ cityId: null });
      this.cities = [];

      if (stateId != null && stateId !== '') {
        this.loadCities(stateId);
      }
    });
  }

  loadCountries() {
    this.service.getCountries().subscribe((res: any) => {
      this.countries = Array.isArray(res?.data) ? res.data : Array.isArray(res) ? res : [];
    });
  }

  loadStates(countryId: number) {
    this.service.getStates(countryId).subscribe((res: any) => {
      this.states = Array.isArray(res?.data) ? res.data : Array.isArray(res) ? res : [];
    });
  }

  loadCities(stateId: number) {
    this.service.getCities(stateId).subscribe((res: any) => {
      this.cities = Array.isArray(res?.data) ? res.data : Array.isArray(res) ? res : [];
    });
  }

  // =========================
  // DROPDOWN CHANGE EVENTS
  // =========================

  onCountryChange(event: any) {
    const countryId = event?.value ?? this.f['countryId'].value;

    this.form.patchValue({
      stateId: null,
      cityId: null
    });

    this.states = [];
    this.cities = [];

    if (countryId != null && countryId !== '') {
      this.loadStates(countryId);
    }

    this.setMobileValidator();
  }

  onStateChange(event: any) {
    const stateId = event?.value ?? this.f['stateId'].value;

    this.form.patchValue({
      cityId: null
    });

    this.cities = [];

    if (stateId != null && stateId !== '') {
      this.loadCities(stateId);
    }
  }

  // =========================
  // VALIDATION HELPERS
  // =========================

  isFieldInvalid(field: string): boolean {
    const control = this.form.get(field);
    return !!(control && control.invalid && (control.dirty || control.touched));
  }

  getFieldError(field: string): string {
    const control = this.form.get(field);

    if (control?.errors?.['required']) {
      return 'This field is required';
    }

    if (control?.errors?.['email']) {
      return 'Please enter a valid email address';
    }

    if (control?.errors?.['pattern']) {
      if (field === 'mobileNumber') {
        return this.getMobileError();
      }
      if (field === 'panNumber') {
        return 'Please enter a valid PAN card number (e.g. ABCDE1234F)';
      }
      if (field === 'passportNumber') {
        return 'Please enter a valid passport number (A1234567)';
      }
      return 'Please enter a valid value';
    }

    if (control?.errors?.['joinTooYoung']) {
      return 'Employee must be at least 18 years old on joining date';
    }

    if (control?.errors?.['joinBeforeBirth']) {
      return 'Joining date must be after birth date';
    }

    if (control?.errors?.['dateInFuture']) {
      return 'Date must be earlier than today';
    }

    return '';
  }

  shouldShowStateError(): boolean {
    return !this.f['countryId'].value && this.f['stateId'].touched;
  }

  getStateErrorMessage(): string {
    return 'Please select country first';
  }

  shouldShowCityError(): boolean {
    return !this.f['stateId'].value && this.f['cityId'].touched;
  }

  getCityErrorMessage(): string {
    return 'Please select state first';
  }

  setMobileValidator(): void {
    const countryId = this.f['countryId']?.value;
    const mobileControl = this.form.get('mobileNumber');
    if (!mobileControl) {
      return;
    }

    const isIndia = this.isIndianCountry(countryId);
    const validators = [
      Validators.required,
      Validators.pattern(isIndia ? '^[6-9][0-9]{9}$' : '^[0-9]{7,15}$')
    ];

    mobileControl.setValidators(validators);
    mobileControl.updateValueAndValidity({ onlySelf: true, emitEvent: false });
  }

  isIndianCountry(countryId: any): boolean {
    if (!countryId) {
      return false;
    }

    const country = this.countries.find((c) => c.row_Id === Number(countryId));
    return country?.name?.toString().trim().toLowerCase() === 'india';
  }

  getMobileError(): string {
    const countryId = this.f['countryId']?.value;
    if (this.isIndianCountry(countryId)) {
      return 'Please enter a valid 10-digit Indian mobile number starting with 6-9';
    }
    return 'Please enter a valid mobile number (7-15 digits)';
  }

  joiningDateValidator(): ValidatorFn {
    return (control: AbstractControl): ValidationErrors | null => {
      const joinValue = control.value;
      if (!joinValue) {
        return null;
      }

      const joinDate = new Date(joinValue);
      if (isNaN(joinDate.getTime())) {
        return { invalidDate: true };
      }

      const dobControl = this.form?.get('dateOfBirth');
      const dobValue = dobControl?.value;
      if (!dobValue) {
        return null;
      }

      const dobDate = new Date(dobValue);
      if (isNaN(dobDate.getTime())) {
        return null;
      }

      if (joinDate < dobDate) {
        return { joinBeforeBirth: true };
      }

      let ageAtJoining = joinDate.getFullYear() - dobDate.getFullYear();
      const monthDiff = joinDate.getMonth() - dobDate.getMonth();
      if (monthDiff < 0 || (monthDiff === 0 && joinDate.getDate() < dobDate.getDate())) {
        ageAtJoining--;
      }

      return ageAtJoining >= 18 ? null : { joinTooYoung: true };
    };
  }

}