export interface Employee {
  row_Id?: number;
  firstName: string;
  lastName: string;
  emailAddress: string;
  mobileNumber: string;
  panNumber: string;
  passportNumber: string;
  countryId: number;
  stateId: number;
  cityId: number;
  gender: number;
  isActive: boolean;
  dateOfBirth: Date;
  dateOfJoinee: Date;
  profileImage?: string;
}