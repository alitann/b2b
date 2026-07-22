import 'package:dio/dio.dart';

import '../domain/auth_repository.dart';
import '../domain/portal_user.dart';

class AuthRepositoryImpl implements AuthRepository {
  AuthRepositoryImpl(this._dio);

  final Dio _dio;

  @override
  Future<PortalUser> login({required String username, required String password}) async {
    final response = await _dio.post<Map<String, dynamic>>(
      '/api/v1/auth/login',
      data: {'username': username, 'password': password},
    );

    final data = response.data!;
    return PortalUser(
      id: data['id'] as String,
      displayName: data['displayName'] as String,
      mfaRequired: data['mfaRequired'] as bool,
    );
  }

  @override
  Future<PortalUser> verifyMfa({required String userId, required String totpCode}) async {
    final response = await _dio.post<Map<String, dynamic>>(
      '/api/v1/auth/mfa/verify',
      data: {'userId': userId, 'totpCode': totpCode},
    );

    final data = response.data!;
    return PortalUser(
      id: data['id'] as String,
      displayName: data['displayName'] as String,
      mfaRequired: false,
    );
  }
}
