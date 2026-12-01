// Khai bao mac dinh Riok.Mapperly cho moi assembly *.Modules.*.Application (ADR-0009 QD 2): bat buoc anh xa ca thuoc tinh nguon lan dich.
// Thuoc tinh khong anh xa phai bo qua tuong minh bang [MapperIgnoreSource]/[MapperIgnoreTarget]; chan doan RMG012, RMG020 la loi build (.editorconfig).
// Tep duoc Directory.Build.targets them vao project Application cua module; khong sao chep vao tung module.
using Riok.Mapperly.Abstractions;

[assembly: MapperDefaults(RequiredMappingStrategy = RequiredMappingStrategy.Both)]
