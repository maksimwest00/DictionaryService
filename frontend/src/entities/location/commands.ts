import { locationsApi } from "./api";
import { UpdateLocationRequest } from "./schemas";

export const locationCommands = {
  updateLocation: (id: string, request: UpdateLocationRequest) => {
    return locationsApi.updateLocation(id, request);
  },
  deleteLocation: (id: string) => {
    return locationsApi.deleteLocation(id);
  },
};
