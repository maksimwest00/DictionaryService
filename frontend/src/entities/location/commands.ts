import { locationsApi } from "./api";

export const locationCommands = {
  deleteLocation: (id: string) => {
    return locationsApi.deleteLocation(id);
  },
};
