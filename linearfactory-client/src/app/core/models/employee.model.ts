export interface Employee {
  id: number;
  firstName: string;
  lastName: string;
  email: string;
  phone?: string;
  position: string;
  departmentId: number;
  departmentName?: string;
  hireDate: string;
  isActive: boolean;
}
export interface Department { id: number; name: string; description?: string; managerId?: number; managerName?: string; }
export interface Certification { id: number; name: string; issuingBody: string; validityYears: number; }
export interface EmployeeCertification { employeeId: number; certificationId: number; certificationName?: string; issueDate: string; expiryDate?: string; }
