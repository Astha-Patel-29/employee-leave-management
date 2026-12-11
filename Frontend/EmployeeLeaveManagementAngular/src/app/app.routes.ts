import { Routes } from '@angular/router';
import { Login } from './pages/login/login';
import { Dashboard } from './pages/dashboard/dashboard';
import { ApplyLeave } from './pages/apply-leave/apply-leave';
import { AttendanceHistory } from './pages/attendance-history/attendance-history';

export const routes: Routes = [
  {
    path: 'login',
    component: Login
  },
  {
    path: 'dashboard',
    component: Dashboard
  },
  {
    path: '',
    redirectTo: 'login',
    pathMatch: 'full'
  },
  {
  path: 'apply-leave',
  component: ApplyLeave
},
{
  path: 'leave-history',
  loadComponent: () =>
    import('./pages/leave-history/leave-history')
      .then(m => m.LeaveHistory)
},
{
  path: 'attendance-history',
  component: AttendanceHistory
},
{
  path: 'admin/dashboard',
  loadComponent: () =>
    import('./pages/admin/admin-dashboard/admin-dashboard')
      .then(m => m.AdminDashboard)
},
{
  path: 'admin/departments',
  loadComponent: () =>
    import('./pages/admin/department-management/department-management')
      .then(m => m.DepartmentManagement)
},
{
  path: 'admin/employees',
  loadComponent: () =>
    import('./pages/admin/employee-management/employee-management')
      .then(m => m.EmployeeManagement)
},
{
  path: 'admin/leaves',
  loadComponent: () =>
    import('./pages/admin/leave-management/leave-management')
      .then(m => m.LeaveManagement)
}

];