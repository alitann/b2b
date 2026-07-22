import 'portal_user.dart';

abstract class AuthRepository {
  Future<PortalUser> login({required String username, required String password});

  Future<PortalUser> verifyMfa({required String userId, required String totpCode});
}
