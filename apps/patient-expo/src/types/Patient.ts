export interface Patient {
  patientId: string;
  MRN: string;
  name: string;
  DOB: string;
  gender: string;
  email: string;
  mobile: string;
  address: string;
  languagePreference?: string;
  accessibilitySettings?: string;
  createdAt?: string;
  updatedAt?: string;
}
