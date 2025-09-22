import { Role } from "./Constant/role.constant";

export interface UserModel {
    id: string;
    username: string;
    password: string;
    role: Role;
    amapId: string;
}