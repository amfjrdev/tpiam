import 'package:flutter_bloc/flutter_bloc.dart';
import 'package:dio/dio.dart';
import '../../repositories/auth_repository.dart';
import 'auth_event.dart';
import 'auth_state.dart';

class AuthBloc extends Bloc<AuthEvent, AuthState> {
  final AuthRepository _authRepository;

  AuthBloc(this._authRepository) : super(AuthInitial()) {
    on<LoginRequested>(_onLoginRequested);
  }

  Future<void> _onLoginRequested(
    LoginRequested event,
    Emitter<AuthState> emit,
  ) async {
    // Validate email format
    final emailRegex = RegExp(r'^[\w-.]+@([\w-]+\.)+[\w-]{2,4}$');
    if (!emailRegex.hasMatch(event.email)) {
      emit(ValidationError('Invalid email format.'));
      return;
    }

    // Validate password length
    if (event.password.length < 8) {
      emit(ValidationError('Password must be at least 8 characters.'));
      return;
    }

    emit(AuthLoading());

    try {
      final userId = await _authRepository.login(event.email, event.password);
      emit(AuthSuccess(userId));
    } on DioException catch (e) {
      final msg = e.response?.data['message'] ?? 'Login failed.';
      emit(AuthFailure(msg));
    } catch (_) {
      emit(AuthFailure('Unexpected error. Please try again.'));
    }
  }
}
