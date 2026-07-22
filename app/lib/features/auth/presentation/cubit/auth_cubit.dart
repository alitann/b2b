import 'package:flutter_bloc/flutter_bloc.dart';

import '../../domain/auth_repository.dart';
import 'auth_state.dart';

class AuthCubit extends Cubit<AuthState> {
  AuthCubit(this._authRepository) : super(const AuthInitial());

  final AuthRepository _authRepository;

  Future<void> login({required String username, required String password}) async {
    emit(const AuthLoading());
    try {
      final user = await _authRepository.login(username: username, password: password);
      emit(user.mfaRequired ? AuthMfaRequired(user.id) : AuthAuthenticated(user));
    } catch (error) {
      emit(AuthFailure(error.toString()));
    }
  }

  Future<void> verifyMfa({required String userId, required String totpCode}) async {
    emit(const AuthLoading());
    try {
      final user = await _authRepository.verifyMfa(userId: userId, totpCode: totpCode);
      emit(AuthAuthenticated(user));
    } catch (error) {
      emit(AuthFailure(error.toString()));
    }
  }
}
