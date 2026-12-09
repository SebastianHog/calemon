// TODO: Add real auth
const useAuth = () => {
  const {
    data: user,
    error,
    refresh,
  } = useFetch("http://localhost:5102/api/auth/me", {
    key: "auth-me",
    credentials: "include",
    headers: useRequestHeaders(["cookie"]),
  });

  return {
    isLogged: computed(() => !!user.value),
    refresh,
  };
};

export default useAuth;
