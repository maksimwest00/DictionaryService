import { apiClient } from "@/shared/api/axios-instance";
import {
  LocationListItemResponse,
  CreateLocationRequest,
  UpdateLocationRequest,
} from "./schemas";
import { PagedResult } from "@/shared/api/paged-result";

export type GetLocationsByFiltersQuery = {
  search?: string;
  minDepartmentCount?: number;
  sortBy?: string;
  sortDir?: string;
  page?: number;
  pageSize?: number;
};

export const locationsApi = {
  createLocation: (request: CreateLocationRequest): Promise<string> => {
    return apiClient.post<string>("/locations", request);
  },

  getLocations: (
    request: GetLocationsByFiltersQuery,
  ): Promise<PagedResult<LocationListItemResponse>> => {
    return apiClient.get<PagedResult<LocationListItemResponse>>("/locations", {
      params: request,
    });
  },

  updateLocation: (
    id: string,
    request: UpdateLocationRequest,
  ): Promise<string> => {
    return apiClient.patch<string>(`/locations/${id}`, request);
  },

  deleteLocation: (id: string): Promise<string> => {
    return apiClient.delete<string>(`/locations/${id}`);
  },
};
