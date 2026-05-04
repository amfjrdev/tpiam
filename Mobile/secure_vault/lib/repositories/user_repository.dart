import 'package:dio/dio.dart';
import '../core/app_config.dart';
import '../models/user_profile.dart';

class UserRepository {
  final Dio _dio = Dio(BaseOptions(baseUrl: AppConfig.baseUrl));

  Future<UserProfile> getUserProfile(int userId) async {
    final response = await _dio.get('/api/users/$userId');
    return UserProfile.fromJson(response.data);
  }
}
