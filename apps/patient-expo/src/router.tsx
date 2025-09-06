import React from "react";
import { NavigationContainer } from "@react-navigation/native";
import { createStackNavigator } from "@react-navigation/stack";
import { ProfilePage } from "./pages/ProfilePage";
import { PatientSearchPage } from "./pages/PatientSearchPage";
import { StaffPatientViewPage } from "./pages/StaffPatientViewPage";
import { useAuth } from "./hooks/useAuth";

const Stack = createStackNavigator();

export const Router: React.FC = () => {
  const { user } = useAuth();
  return (
    <NavigationContainer>
      <Stack.Navigator>
        {!user ? (
          <Stack.Screen name="Login" component={() => null} />
        ) : (
          <>
            <Stack.Screen name="Profile" component={ProfilePage} />
            <Stack.Screen name="PatientSearch" component={PatientSearchPage} />
            {(user.role === "admin" || user.role === "staff") && (
              <Stack.Screen name="StaffPatientView" component={StaffPatientViewPage} />
            )}
          </>
        )}
      </Stack.Navigator>
    </NavigationContainer>
  );
};
