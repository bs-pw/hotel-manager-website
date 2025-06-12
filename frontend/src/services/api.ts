import axios from 'axios';
const API_URL = 'http://localhost:5001/api';

export interface Hotel {
  id: number;
  name: string;
  category: string;
  country: string;
  checkInTime: string;
  checkOutTime?: string;
  address: string;
  postalCode?: string;
  phoneNumber: string;
  email: string;
  description?: string;
}

export interface HotelDisplay {
  id: number;
  name: string;
  category: string;
  country: string;
}

export interface ExtrasType {
  id: number;
  name: string;
  price: number;
  description: string;
}

export interface RoomStandard {
  id: number;
  name: string;
  description: string;
}

export interface RoomType {
  id: number;
  name: string;
  hotelId: number;
  hotel: Hotel
  capacity: number;
  roomStandardId: number;
  roomStandard: RoomStandard
}

export interface RoomStatus {
  statusId: number;
  statusName: string;
  description: string;
}

export interface Room {
  id: string;
  roomStatus?: RoomStatus;
  roomStatusId?: number;
  roomType?: RoomType;
  roomTypeId?: number;
  floorNumber?: number;
  hotel?: Hotel;
}

export interface FacilityType {
  id: number;
  name: string;
  description: string;
}

export interface AmenityType {
  id: number;
  name: string;
  description: string;
}

export interface Employee {
  id: number;
  firstName: string;
  lastName: string;
  usernameMail?: string;
  password?: string;
}

export interface DisplayRoom {
  id: string;
  roomType_name: string;
  roomType_capacity: number;
  roomType_roomStandard: string;
}

export interface Company {
  id: number;
  companyName: string;
  taxId: string;
}

export interface Person {
  id: number;
  firstName: string;
  lastName: string;
  dateOfBirth: string;
  gender: string;
}

export interface Client {
  id: number;
  company?: Company;
  person?: Person;
}

export interface UserType { }

export interface AppUser {
  id: number;
  usernameMail?: string;
  passwordHash?: string;
  employeeId?: number;
  clientId?: number;
  userTypeId?: number;
  employee?: Employee;
  client?: Client;
  userType?: UserType;
}

export interface UserType {
  id: number;
  name: string;
}

export interface ContactInformationType {
  id: number;
  typeName: string;
}

export interface PaymentMethod {
  methodId: number;
  methodName: string;
}

export interface PaymentAnalytics {
  year: number;
  month: number;
  paymentMethodId: number;
  transactionCount: number;
  totalRevenue: number;
  averageTransactionValue: number;
  paymentMethod: PaymentMethod;
}

export interface PriceAnalytics {
  year: number;
  month: number;
  roomTypeId: number;
  datePeriod: string;
  minPrice: number;
  maxPrice: number;
  roomType: RoomType;
}

export interface CompanyRegistration {
  usernameMail: string;
  password: string;
  preferredLanguage: number;
  companyName: string;
  taxId: string;
}

export interface PersonalRegistration {
  usernameMail: string;
  password: string;
  preferredLanguage: number;
  firstName: string;
  lastName: string;
  dateOfBirth: string
  gender: string;
}

export interface PreferredLanguage {
  languageId: number;
  languageName: string;
}

export interface Reservation {
  id: number;
  clientId: number;
  totalPrice: number;
  client?: Client;
  startDate: string;
  endDate: string;
  numberOfGuests: number;
}

axios.interceptors.request.use((config) => {
  const token = localStorage.getItem("token");
  if (token) {
    config.headers = config.headers || {};
    config.headers.Authorization = `Bearer ${token}`;
  }
  return config;
});

// Hotel

export const getHotels = async (): Promise<Hotel[]> => {
  const response = await axios.get<Hotel[]>(`${API_URL}/hotel`);
  return response.data;
};

export const getHotel = async (id: number): Promise<Hotel> => {
  const response = await axios.get<Hotel>(`${API_URL}/hotel/${id}`);
  return response.data;
};

export const deleteHotel = async (id: number): Promise<void> => {
  await axios.delete(`${API_URL}/hotel/${id}`);
}

export const createHotel = async (hotel: Omit<Hotel, 'id'>): Promise<Hotel> => {
  const response = await axios.post<Hotel>(`${API_URL}/hotel`, hotel);
  return response.data;
}

export const updateHotel = async (id: number, hotel: Omit<Hotel, 'id'>): Promise<Hotel> => {
  const response = await axios.put<Hotel>(`${API_URL}/hotel/${id}`, hotel);
  return response.data;
};

// Rooms

export const getRooms = async (): Promise<Room[]> => {
  const response = await axios.get<Room[]>(`${API_URL}/room`);
  return response.data;
};

export const getRoomsByHotelId = async (hotelId: string): Promise<Room[]> => {
  const response = await axios.get<Room[]>(`${API_URL}/room/by-hotel/${hotelId}`);
  return response.data;
};

export const getRoom = async (id: string): Promise<Room> => {
  const response = await axios.get<Room>(`${API_URL}/room/${id}`);
  return response.data;
};

export const deleteRoom = async (id: string): Promise<void> => {
  await axios.delete(`${API_URL}/room/${id}`);
};

export const createRoom = async (room: Omit<Room, 'id'>): Promise<Room> => {
  const response = await axios.post<Room>(`${API_URL}/room`, room);
  return response.data;
};

export const updateRoom = async (id: string, room: Omit<Room, 'id'>): Promise<Room> => {
  const response = await axios.put<Room>(`${API_URL}/room/${id}`, room);
  return response.data;
};

// RoomStatus
export const getRoomStatus = async (): Promise<RoomStatus[]> => {
  const response = await axios.get<RoomStatus[]>(`${API_URL}/roomstatus`);
  return response.data;
};

// RoomType
export const getRoomTypes = async (): Promise<RoomType[]> => {
  const response = await axios.get<RoomType[]>(`${API_URL}/roomtype`);
  return response.data;
};

// Room Standard

export const getRoomStandards = async (): Promise<RoomStandard[]> => {
  const response = await axios.get<RoomStandard[]>(`${API_URL}/roomstandard`);
  return response.data;
};

export const getRoomStandard = async (id: string): Promise<RoomStandard> => {
  const response = await axios.get<RoomStandard>(`${API_URL}/roomstandard/${id}`);
  return response.data;
};

export const deleteRoomStandard = async (id: number): Promise<void> => {
  await axios.delete(`${API_URL}/roomstandard/${id}`);
};

export const createRoomStandard = async (standard: Omit<RoomStandard, 'id'>): Promise<RoomStandard> => {
  const response = await axios.post<RoomStandard>(`${API_URL}/roomstandard`, standard);
  return response.data;
};

export const updateRoomStandard = async (id: number, standard: Omit<RoomStandard, 'id'>): Promise<RoomStandard> => {
  const response = await axios.put<RoomStandard>(`${API_URL}/roomstandard/${id}`, standard);
  return response.data;
};


// AmenityType

export const getAmenities = async (): Promise<AmenityType[]> => {
  const response = await axios.get<AmenityType[]>(`${API_URL}/amenitytype`);
  return response.data;
};

export const getAmenity = async (id: string): Promise<AmenityType> => {
  const response = await axios.get<AmenityType>(`${API_URL}/amenitytype/${id}`);
  return response.data;
}

export const deleteAmenity = async (id: number): Promise<void> => {
  await axios.delete(`${API_URL}/amenitytype/${id}`);
}

export const createAmenity = async (amenity: Omit<AmenityType, 'id'>): Promise<AmenityType> => {
  const response = await axios.post<AmenityType>(`${API_URL}/amenitytype`, amenity);
  return response.data;
};

export const updateAmenity = async (id: number, amenity: Omit<AmenityType, 'id'>): Promise<AmenityType> => {
  const response = await axios.put<AmenityType>(`${API_URL}/amenitytype/${id}`, amenity);
  return response.data;
};

// ExtrasType

export const getExtrasType = async (): Promise<ExtrasType[]> => {
  const response = await axios.get<ExtrasType[]>(`${API_URL}/extrastype`);
  return response.data;
};

export const getExtra = async (id: string): Promise<ExtrasType> => {
  const response = await axios.get<ExtrasType>(`${API_URL}/extrastype/${id}`);
  return response.data;
}

export const deleteExtra = async (id: number): Promise<void> => {
  await axios.delete(`${API_URL}/extrastype/${id}`);
}

export const createExtra = async (extra: Omit<ExtrasType, 'id'>): Promise<ExtrasType> => {
  const response = await axios.post<ExtrasType>(`${API_URL}/extrastype`, extra);
  return response.data;
};

export const updateExtra = async (id: number, extra: Omit<ExtrasType, 'id'>): Promise<ExtrasType> => {
  const response = await axios.put<ExtrasType>(`${API_URL}/extrastype/${id}`, extra);
  return response.data;
};

// FacilityType

export const getFacilityType = async (): Promise<FacilityType[]> => {
  const response = await axios.get<FacilityType[]>(`${API_URL}/facilitytype`);
  return response.data;
}

export const getFacility = async (id: string): Promise<FacilityType> => {
  const response = await axios.get<FacilityType>(`${API_URL}/facilitytype/${id}`);
  return response.data;
}

export const deleteFacility = async (id: number): Promise<void> => {
  await axios.delete(`${API_URL}/facilitytype/${id}`);
}

export const createFacility = async (facility: Omit<FacilityType, 'id'>): Promise<FacilityType> => {
  const response = await axios.post<FacilityType>(`${API_URL}/facilitytype`, facility);
  return response.data;
};

export const updateFacility = async (id: number, facility: Omit<FacilityType, 'id'>): Promise<FacilityType> => {
  const response = await axios.put<FacilityType>(`${API_URL}/facilitytype/${id}`, facility);
  return response.data;
};

// AppUser
export const getAppUsers = async (): Promise<AppUser[]> => {
  const response = await axios.get<AppUser[]>(`${API_URL}/appuser`);
  return response.data;
}

export const getAppUser = async (id: string): Promise<AppUser> => {
  const response = await axios.get<AppUser>(`${API_URL}/appuser/${id}`);
  return response.data;
}

export const getAppUserByEmployeeId = async (employeeId: number): Promise<AppUser | null> => {
  try {
    const response = await axios.get<AppUser>(`${API_URL}/appuser/by-employee/${employeeId}`);
    return response.data;
  } catch (error) {
    if (axios.isAxiosError(error) && error.response?.status === 404) {
      return null; // Employee not found
    }
    throw error; // Re-throw other errors
  }
}

export const updateAppUser = async (id: number, appUser: Omit<AppUser, 'id'>): Promise<AppUser> => {
  const response = await axios.put<AppUser>(`${API_URL}/appuser/${id}`, appUser);
  return response.data;
};

// UserType

export const getUserTypes = async (): Promise<UserType[]> => {
  const response = await axios.get<UserType[]>(`${API_URL}/usertype`);
  return response.data;
}

// Employee

export const getEmployees = async (): Promise<Employee[]> => {
  const response = await axios.get<Employee[]>(`${API_URL}/employee`);
  return response.data;
}

export const getEmployee = async (id: string): Promise<Employee> => {
  const response = await axios.get<Employee>(`${API_URL}/employee/${id}`);
  return response.data;
}

export const deleteEmployee = async (id: number): Promise<void> => {
  await axios.delete(`${API_URL}/employee/${id}`);
}

export const createEmployee = async (employee: Omit<Employee, 'id'>): Promise<Employee> => {
  const response = await axios.post<Employee>(`${API_URL}/employee`, employee);
  return response.data;
};

export const updateEmployee = async (id: number, employee: Omit<Employee, 'id'>): Promise<Employee> => {
  const response = await axios.put<Employee>(`${API_URL}/employee/${id}`, employee);
  return response.data;
};

// Company

export const getCompanies = async (): Promise<Company[]> => {
  const response = await axios.get<Company[]>(`${API_URL}/company`);
  return response.data;
}

export const getCompany = async (id: string): Promise<Company> => {
  const response = await axios.get<Company>(`${API_URL}/company/${id}`);
  return response.data;
}

export const deleteCompany = async (id: number): Promise<void> => {
  await axios.delete(`${API_URL}/company/${id}`);
}

export const createCompany = async (company: Omit<Company, 'id'>): Promise<Company> => {
  const response = await axios.post<Company>(`${API_URL}/company`, company);
  return response.data;
};

export const updateCompany = async (id: number, company: Omit<Company, 'id'>): Promise<Company> => {
  const response = await axios.put<Company>(`${API_URL}/company/${id}`, company);
  return response.data;
};

// Person
export const getPersons = async (): Promise<Person[]> => {
  const response = await axios.get<Person[]>(`${API_URL}/person`);
  return response.data;
}
export const getPerson = async (id: string): Promise<Person> => {
  const response = await axios.get<Person>(`${API_URL}/person/${id}`);
  return response.data;
}
export const deletePerson = async (id: number): Promise<void> => {
  await axios.delete(`${API_URL}/person/${id}`);
}
export const createPerson = async (person: Omit<Person, 'id'>): Promise<Person> => {
  const response = await axios.post<Person>(`${API_URL}/person`, person);
  return response.data;
};
export const updatePerson = async (id: number, person: Omit<Person, 'id'>): Promise<Person> => {
  const response = await axios.put<Person>(`${API_URL}/person/${id}`, person);
  return response.data;
};

// ContactInformationType

export const getContactInformationTypes = async (): Promise<ContactInformationType[]> => {
  const response = await axios.get<ContactInformationType[]>(`${API_URL}/contactinformationtype`);
  return response.data;
}

export const getContactInformationType = async (id: string): Promise<ContactInformationType> => {
  const response = await axios.get<ContactInformationType>(`${API_URL}/contactinformationtype/${id}`);
  return response.data;
}

export const deleteContactInformationType = async (id: number): Promise<void> => {
  await axios.delete(`${API_URL}/contactinformationtype/${id}`);
}

export const createContactInformationType = async (contactInfoType: Omit<ContactInformationType, 'id'>): Promise<ContactInformationType> => {
  const response = await axios.post<ContactInformationType>(`${API_URL}/contactinformationtype`, contactInfoType);
  return response.data;
};

export const updateContactInformationType = async (id: number, contactInfoType: Omit<ContactInformationType, 'id'>): Promise<ContactInformationType> => {
  const response = await axios.put<ContactInformationType>(`${API_URL}/contactinformationtype/${id}`, contactInfoType);
  return response.data;
};

// PaymentMethod

export const getPaymentMethods = async (): Promise<PaymentMethod[]> => {
  const response = await axios.get<PaymentMethod[]>(`${API_URL}/PaymentMethod`);
  return response.data;
}

export const getPaymentMethod = async (id: string): Promise<PaymentMethod> => {
  const response = await axios.get<PaymentMethod>(`${API_URL}/PaymentMethod/${id}`);
  return response.data;
}

export const deletePaymentMethod = async (id: number): Promise<void> => {
  await axios.delete(`${API_URL}/PaymentMethod/${id}`);
}

export const createPaymentMethod = async (paymentMethod: Omit<PaymentMethod, 'methodId'>): Promise<PaymentMethod> => {
  const response = await axios.post<PaymentMethod>(`${API_URL}/PaymentMethod`, paymentMethod);
  return response.data;
};

export const updatePaymentMethod = async (id: number, contactInfoType: Omit<PaymentMethod, 'methodId'>): Promise<PaymentMethod> => {
  const response = await axios.put<PaymentMethod>(`${API_URL}/PaymentMethod/${id}`, contactInfoType);
  return response.data;
};

// PreferredLanguage
export const getPreferredLanguages = async (): Promise<PreferredLanguage[]> => {
  const response = await axios.get<PreferredLanguage[]>(`${API_URL}/PreferredLanguage`);
  return response.data;
}

//Payment Analytics

export const getPaymentAnalytics = async (): Promise<PaymentAnalytics[]> => {
  const response = await axios.get<PaymentAnalytics[]>(`${API_URL}/PaymentAnalytics`);
  return response.data;
}

// Price Analytics
export const getPriceAnalytics = async (): Promise<PriceAnalytics[]> => {
  const response = await axios.get<PriceAnalytics[]>(`${API_URL}/PriceAnalytics`);
  return response.data;
}

// Authentication

export async function login(username: string, password: string) {
  const response = await axios.post(`${API_URL}/auth/login`, { username, password });
  return response.data;
}

//registration
export async function registerCompany(data: CompanyRegistration) {
  const response = await axios.post(`${API_URL}/company`, data);
  return response.data;
}

export async function registerPersonal(data: PersonalRegistration) {
  const response = await axios.post(`${API_URL}/person`, data);
  return response.data;
}

// Reservation
export const getReservations = async (): Promise<Reservation[]> => {
  const response = await axios.get<Reservation[]>(`${API_URL}/reservation`);
  return response.data;
}

export const getReservation = async (id: number): Promise<Reservation> => {
  const response = await axios.get<Reservation>(`${API_URL}/reservation/${id}`);
  return response.data;
}

export const getReservationsByClientId = async (clientId: number): Promise<Reservation[]> => {
  const response = await axios.get<Reservation[]>(`${API_URL}/reservation/by-client/${clientId}`);
  return response.data;
}