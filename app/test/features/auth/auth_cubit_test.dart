import 'package:bayi_portal/features/auth/domain/auth_repository.dart';
import 'package:bayi_portal/features/auth/domain/portal_user.dart';
import 'package:bayi_portal/features/auth/presentation/cubit/auth_cubit.dart';
import 'package:bayi_portal/features/auth/presentation/cubit/auth_state.dart';
import 'package:bloc_test/bloc_test.dart';
import 'package:flutter_test/flutter_test.dart';
import 'package:mocktail/mocktail.dart';

class _MockAuthRepository extends Mock implements AuthRepository {}

void main() {
  late _MockAuthRepository authRepository;

  setUp(() {
    authRepository = _MockAuthRepository();
  });

  const user = PortalUser(id: 'u1', displayName: 'Test Kullanıcı', mfaRequired: false);
  const mfaUser = PortalUser(id: 'u2', displayName: 'Bayi Kullanıcısı', mfaRequired: true);

  blocTest<AuthCubit, AuthState>(
    'MFA gerekmiyorsa login sonrası AuthAuthenticated yayınlar',
    build: () {
      when(() => authRepository.login(username: 'emre', password: '1234'))
          .thenAnswer((_) async => user);
      return AuthCubit(authRepository);
    },
    act: (cubit) => cubit.login(username: 'emre', password: '1234'),
    expect: () => [const AuthLoading(), const AuthAuthenticated(user)],
  );

  blocTest<AuthCubit, AuthState>(
    'Bayi kullanıcısı MFA gerektiriyorsa AuthMfaRequired yayınlar',
    build: () {
      when(() => authRepository.login(username: 'bayi1', password: '1234'))
          .thenAnswer((_) async => mfaUser);
      return AuthCubit(authRepository);
    },
    act: (cubit) => cubit.login(username: 'bayi1', password: '1234'),
    expect: () => [const AuthLoading(), const AuthMfaRequired('u2')],
  );

  blocTest<AuthCubit, AuthState>(
    'Login başarısız olursa AuthFailure yayınlar',
    build: () {
      when(() => authRepository.login(username: 'emre', password: 'yanlis'))
          .thenThrow(Exception('Geçersiz kullanıcı adı veya şifre'));
      return AuthCubit(authRepository);
    },
    act: (cubit) => cubit.login(username: 'emre', password: 'yanlis'),
    expect: () => [const AuthLoading(), isA<AuthFailure>()],
  );
}
