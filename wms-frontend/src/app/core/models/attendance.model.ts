export interface Attendance {
  attendanceId: number; empId: number; employeeName: string;
  checkIn: string; checkOut: string | null;
  totalHours: number | null; workMode: string; attendanceDate: string;
}
export interface CheckInRequest { empId: number; workMode: string; }
export interface CheckOutRequest { empId: number; }