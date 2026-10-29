
verified-original-ELF:     file format elf64-x86-64


Disassembly of section .text:

0000000000cc214e <_ZN17KFightTeamManager24On_eTEAM_OPER_SYNC_SCOREEyPhj@@Base+0x22260>:
  cc214e:	55                   	push   rbp
  cc214f:	48 89 e5             	mov    rbp,rsp
  cc2152:	53                   	push   rbx
  cc2153:	48 83 ec 38          	sub    rsp,0x38
  cc2157:	48 89 7d d8          	mov    QWORD PTR [rbp-0x28],rdi
  cc215b:	89 75 d4             	mov    DWORD PTR [rbp-0x2c],esi
  cc215e:	89 55 d0             	mov    DWORD PTR [rbp-0x30],edx
  cc2161:	89 4d cc             	mov    DWORD PTR [rbp-0x34],ecx
  cc2164:	44 89 45 c8          	mov    DWORD PTR [rbp-0x38],r8d
  cc2168:	8b 4d cc             	mov    ecx,DWORD PTR [rbp-0x34]
  cc216b:	8b 55 d0             	mov    edx,DWORD PTR [rbp-0x30]
  cc216e:	8b 5d d4             	mov    ebx,DWORD PTR [rbp-0x2c]
  cc2171:	48 8b 45 d8          	mov    rax,QWORD PTR [rbp-0x28]
  cc2175:	89 de                	mov    esi,ebx
  cc2177:	48 89 c7             	mov    rdi,rax
  cc217a:	e8 c1 fe ff ff       	call   cc2040 <_ZN17KFightTeamManager24On_eTEAM_OPER_SYNC_SCOREEyPhj@@Base+0x22152>
  cc217f:	48 89 45 e0          	mov    QWORD PTR [rbp-0x20],rax
  cc2183:	8b 45 c8             	mov    eax,DWORD PTR [rbp-0x38]
  cc2186:	89 45 ec             	mov    DWORD PTR [rbp-0x14],eax
  cc2189:	48 83 7d e0 00       	cmp    QWORD PTR [rbp-0x20],0x0
  cc218e:	74 34                	je     cc21c4 <_ZN17KFightTeamManager24On_eTEAM_OPER_SYNC_SCOREEyPhj@@Base+0x222d6>
  cc2190:	48 8b 45 e0          	mov    rax,QWORD PTR [rbp-0x20]
  cc2194:	8b 58 04             	mov    ebx,DWORD PTR [rax+0x4]
  cc2197:	48 8b 45 e0          	mov    rax,QWORD PTR [rbp-0x20]
  cc219b:	8b 40 08             	mov    eax,DWORD PTR [rax+0x8]
  cc219e:	83 c0 64             	add    eax,0x64
  cc21a1:	89 c1                	mov    ecx,eax
  cc21a3:	0f af 4d c8          	imul   ecx,DWORD PTR [rbp-0x38]
  cc21a7:	ba 1f 85 eb 51       	mov    edx,0x51eb851f
  cc21ac:	89 c8                	mov    eax,ecx
  cc21ae:	f7 ea                	imul   edx
  cc21b0:	c1 fa 05             	sar    edx,0x5
  cc21b3:	89 c8                	mov    eax,ecx
  cc21b5:	c1 f8 1f             	sar    eax,0x1f
  cc21b8:	89 d1                	mov    ecx,edx
  cc21ba:	29 c1                	sub    ecx,eax
  cc21bc:	89 c8                	mov    eax,ecx
  cc21be:	8d 04 03             	lea    eax,[rbx+rax*1]
  cc21c1:	89 45 c8             	mov    DWORD PTR [rbp-0x38],eax
  cc21c4:	8b 45 c8             	mov    eax,DWORD PTR [rbp-0x38]
  cc21c7:	48 83 c4 38          	add    rsp,0x38
  cc21cb:	5b                   	pop    rbx
  cc21cc:	c9                   	leave
  cc21cd:	c3                   	ret
