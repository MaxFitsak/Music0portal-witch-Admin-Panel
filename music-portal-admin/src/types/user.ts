export interface UserAdminDto {
  id: number;
  firstName: string;
  lastName: string;
  nickname: string;
  email: string;
  role: number | string;
  isPendingMusician: boolean;
}
