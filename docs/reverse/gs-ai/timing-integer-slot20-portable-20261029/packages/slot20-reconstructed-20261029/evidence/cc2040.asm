
verified-original-ELF:     file format elf64-x86-64


Disassembly of section .text:

0000000000cc2040 <_ZN17KFightTeamManager24On_eTEAM_OPER_SYNC_SCOREEyPhj@@Base+0x22152>:
  cc2040:	55                   	push   rbp
  cc2041:	48 89 e5             	mov    rbp,rsp
  cc2044:	48 83 ec 60          	sub    rsp,0x60
  cc2048:	48 89 7d b8          	mov    QWORD PTR [rbp-0x48],rdi
  cc204c:	89 75 b4             	mov    DWORD PTR [rbp-0x4c],esi
  cc204f:	89 55 b0             	mov    DWORD PTR [rbp-0x50],edx
  cc2052:	89 4d ac             	mov    DWORD PTR [rbp-0x54],ecx
  cc2055:	83 7d b0 00          	cmp    DWORD PTR [rbp-0x50],0x0
  cc2059:	78 06                	js     cc2061 <_ZN17KFightTeamManager24On_eTEAM_OPER_SYNC_SCOREEyPhj@@Base+0x22173>
  cc205b:	83 7d b0 02          	cmp    DWORD PTR [rbp-0x50],0x2
  cc205f:	7e 0a                	jle    cc206b <_ZN17KFightTeamManager24On_eTEAM_OPER_SYNC_SCOREEyPhj@@Base+0x2217d>
  cc2061:	b8 00 00 00 00       	mov    eax,0x0
  cc2066:	e9 e0 00 00 00       	jmp    cc214b <_ZN17KFightTeamManager24On_eTEAM_OPER_SYNC_SCOREEyPhj@@Base+0x2225d>
  cc206b:	8b 45 b0             	mov    eax,DWORD PTR [rbp-0x50]
  cc206e:	48 63 d0             	movsxd rdx,eax
  cc2071:	48 89 d0             	mov    rax,rdx
  cc2074:	48 01 c0             	add    rax,rax
  cc2077:	48 01 d0             	add    rax,rdx
  cc207a:	48 83 c0 01          	add    rax,0x1
  cc207e:	48 c1 e0 04          	shl    rax,0x4
  cc2082:	48 03 45 b8          	add    rax,QWORD PTR [rbp-0x48]
  cc2086:	48 8d 55 b4          	lea    rdx,[rbp-0x4c]
  cc208a:	48 89 d6             	mov    rsi,rdx
  cc208d:	48 89 c7             	mov    rdi,rax
  cc2090:	e8 5b 69 00 00       	call   cc89f0 <_ZN17KFightTeamManager24On_eTEAM_OPER_SYNC_SCOREEyPhj@@Base+0x28b02>
  cc2095:	48 89 45 d0          	mov    QWORD PTR [rbp-0x30],rax
  cc2099:	8b 45 b0             	mov    eax,DWORD PTR [rbp-0x50]
  cc209c:	48 63 d0             	movsxd rdx,eax
  cc209f:	48 89 d0             	mov    rax,rdx
  cc20a2:	48 01 c0             	add    rax,rax
  cc20a5:	48 01 d0             	add    rax,rdx
  cc20a8:	48 83 c0 01          	add    rax,0x1
  cc20ac:	48 c1 e0 04          	shl    rax,0x4
  cc20b0:	48 03 45 b8          	add    rax,QWORD PTR [rbp-0x48]
  cc20b4:	48 89 c7             	mov    rdi,rax
  cc20b7:	e8 5a 69 00 00       	call   cc8a16 <_ZN17KFightTeamManager24On_eTEAM_OPER_SYNC_SCOREEyPhj@@Base+0x28b28>
  cc20bc:	48 89 45 e0          	mov    QWORD PTR [rbp-0x20],rax
  cc20c0:	48 8d 55 e0          	lea    rdx,[rbp-0x20]
  cc20c4:	48 8d 45 d0          	lea    rax,[rbp-0x30]
  cc20c8:	48 89 d6             	mov    rsi,rdx
  cc20cb:	48 89 c7             	mov    rdi,rax
  cc20ce:	e8 5d 69 00 00       	call   cc8a30 <_ZN17KFightTeamManager24On_eTEAM_OPER_SYNC_SCOREEyPhj@@Base+0x28b42>
  cc20d3:	84 c0                	test   al,al
  cc20d5:	74 07                	je     cc20de <_ZN17KFightTeamManager24On_eTEAM_OPER_SYNC_SCOREEyPhj@@Base+0x221f0>
  cc20d7:	b8 00 00 00 00       	mov    eax,0x0
  cc20dc:	eb 6d                	jmp    cc214b <_ZN17KFightTeamManager24On_eTEAM_OPER_SYNC_SCOREEyPhj@@Base+0x2225d>
  cc20de:	48 8d 45 d0          	lea    rax,[rbp-0x30]
  cc20e2:	48 89 c7             	mov    rdi,rax
  cc20e5:	e8 68 69 00 00       	call   cc8a52 <_ZN17KFightTeamManager24On_eTEAM_OPER_SYNC_SCOREEyPhj@@Base+0x28b64>
  cc20ea:	48 8d 50 08          	lea    rdx,[rax+0x8]
  cc20ee:	48 8d 45 ac          	lea    rax,[rbp-0x54]
  cc20f2:	48 89 c6             	mov    rsi,rax
  cc20f5:	48 89 d7             	mov    rdi,rdx
  cc20f8:	e8 6b 69 00 00       	call   cc8a68 <_ZN17KFightTeamManager24On_eTEAM_OPER_SYNC_SCOREEyPhj@@Base+0x28b7a>
  cc20fd:	48 89 45 c0          	mov    QWORD PTR [rbp-0x40],rax
  cc2101:	48 8d 45 d0          	lea    rax,[rbp-0x30]
  cc2105:	48 89 c7             	mov    rdi,rax
  cc2108:	e8 45 69 00 00       	call   cc8a52 <_ZN17KFightTeamManager24On_eTEAM_OPER_SYNC_SCOREEyPhj@@Base+0x28b64>
  cc210d:	48 83 c0 08          	add    rax,0x8
  cc2111:	48 89 c7             	mov    rdi,rax
  cc2114:	e8 75 69 00 00       	call   cc8a8e <_ZN17KFightTeamManager24On_eTEAM_OPER_SYNC_SCOREEyPhj@@Base+0x28ba0>
  cc2119:	48 89 45 f0          	mov    QWORD PTR [rbp-0x10],rax
  cc211d:	48 8d 55 f0          	lea    rdx,[rbp-0x10]
  cc2121:	48 8d 45 c0          	lea    rax,[rbp-0x40]
  cc2125:	48 89 d6             	mov    rsi,rdx
  cc2128:	48 89 c7             	mov    rdi,rax
  cc212b:	e8 78 69 00 00       	call   cc8aa8 <_ZN17KFightTeamManager24On_eTEAM_OPER_SYNC_SCOREEyPhj@@Base+0x28bba>
  cc2130:	84 c0                	test   al,al
  cc2132:	74 07                	je     cc213b <_ZN17KFightTeamManager24On_eTEAM_OPER_SYNC_SCOREEyPhj@@Base+0x2224d>
  cc2134:	b8 00 00 00 00       	mov    eax,0x0
  cc2139:	eb 10                	jmp    cc214b <_ZN17KFightTeamManager24On_eTEAM_OPER_SYNC_SCOREEyPhj@@Base+0x2225d>
  cc213b:	48 8d 45 c0          	lea    rax,[rbp-0x40]
  cc213f:	48 89 c7             	mov    rdi,rax
  cc2142:	e8 83 69 00 00       	call   cc8aca <_ZN17KFightTeamManager24On_eTEAM_OPER_SYNC_SCOREEyPhj@@Base+0x28bdc>
  cc2147:	48 83 c0 04          	add    rax,0x4
  cc214b:	c9                   	leave
  cc214c:	c3                   	ret
