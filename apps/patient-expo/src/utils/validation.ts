export function validateProfile(form: any) {
  const errors: any = {};
  if (!form.email || !/^[^@\s]+@[^@\s]+\.[^@\s]+$/.test(form.email)) {
    errors.email = "Invalid email format";
  }
  if (form.mobile && !/^\+?[1-9]\d{1,14}$/.test(form.mobile)) {
    errors.mobile = "Invalid phone format (must include country code)";
  }
  if (form.DOB && new Date(form.DOB) >= new Date()) {
    errors.DOB = "DOB must be in the past";
  }
  return errors;
}
