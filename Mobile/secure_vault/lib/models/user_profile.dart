class UserProfile {
  final int id;
  final String email;
  final String role;
  final DateTime joinDate;

  UserProfile({
    required this.id,
    required this.email,
    required this.role,
    required this.joinDate,
  });

  factory UserProfile.fromJson(Map<String, dynamic> json) => UserProfile(
        id: json['id'],
        email: json['email'],
        role: json['role'],
        joinDate: DateTime.parse(json['joinDate']),
      );
}
