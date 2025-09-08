import React from "react";
import { NavigationContainer } from "@react-navigation/native";
import { createStackNavigator } from "@react-navigation/stack";
import { ProfilePage } from "./pages/ProfilePage";
import { PatientSearchPage } from "./pages/PatientSearchPage";
import { StaffPatientViewPage } from "./pages/StaffPatientViewPage";
import { DashboardPage } from "./pages/DashboardPage";
import { SampleThemeUsage } from "./components/SampleThemeUsage";
import { useAuth } from "./hooks/useAuth";
import { View, Text, Button } from "react-native";
import { ConsentManagementScreen } from "./pages/ConsentManagementScreen";
import { AuditLogScreen } from "./pages/AuditLogScreen";

const Stack = createStackNavigator();

const LoginPage: React.FC = () => {
  // Placeholder login page
  return (
    <View style={{ flex: 1, justifyContent: "center", alignItems: "center" }}>
      <Text>Login Page (implement as needed)</Text>
      <Button title="Login" onPress={() => {}} />
    </View>
  );
};

const App: React.FC = () => {
  const { user } = useAuth();

  return (
    <NavigationContainer>
      <Stack.Navigator>
        {!user ? (
          <Stack.Screen name="Login" component={LoginPage} />
        ) : (
          <>
            <Stack.Screen name="Dashboard" children={() => <DashboardPage onNavigate={() => {}} activeRoute="dashboard" />} />
            <Stack.Screen name="ThemeDemo" component={SampleThemeUsage} />
            <Stack.Screen name="ConsentManagement" component={ConsentManagementScreen} />
            <Stack.Screen name="AuditLog" component={AuditLogScreen} />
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

export default App;
