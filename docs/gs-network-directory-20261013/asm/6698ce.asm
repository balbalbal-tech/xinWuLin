
SO2GameSvrD.unpacked.elf:     file format elf64-x86-64


Disassembly of section .text:

00000000006698ce:
  6698ce:	55                   	push   rbp
  6698cf:	48 89 e5             	mov    rbp,rsp
  6698d2:	53                   	push   rbx
  6698d3:	48 83 ec 38          	sub    rsp,0x38
  6698d7:	48 89 7d d8          	mov    QWORD PTR [rbp-0x28],rdi
  6698db:	89 75 d4             	mov    DWORD PTR [rbp-0x2c],esi
  6698de:	48 89 55 c8          	mov    QWORD PTR [rbp-0x38],rdx
  6698e2:	89 4d c4             	mov    DWORD PTR [rbp-0x3c],ecx
  6698e5:	48 8b 45 c8          	mov    rax,QWORD PTR [rbp-0x38]
  6698e9:	48 89 45 e0          	mov    QWORD PTR [rbp-0x20],rax
  6698ed:	48 8b 45 e0          	mov    rax,QWORD PTR [rbp-0x20]
  6698f1:	0f b6 40 01          	movzx  eax,BYTE PTR [rax+0x1]
  6698f5:	3c 02                	cmp    al,0x2
  6698f7:	74 10                	je     669909
  6698f9:	48 8b 45 e0          	mov    rax,QWORD PTR [rbp-0x20]
  6698fd:	0f b6 40 01          	movzx  eax,BYTE PTR [rax+0x1]
  669901:	3c 03                	cmp    al,0x3
  669903:	0f 85 86 00 00 00    	jne    66998f
  669909:	48 8b 45 e0          	mov    rax,QWORD PTR [rbp-0x20]
  66990d:	0f b6 40 02          	movzx  eax,BYTE PTR [rax+0x2]
  669911:	3c 02                	cmp    al,0x2
  669913:	74 0c                	je     669921
  669915:	48 8b 45 e0          	mov    rax,QWORD PTR [rbp-0x20]
  669919:	0f b6 40 02          	movzx  eax,BYTE PTR [rax+0x2]
  66991d:	3c 03                	cmp    al,0x3
  66991f:	75 71                	jne    669992
  669921:	48 8b 45 e0          	mov    rax,QWORD PTR [rbp-0x20]
  669925:	0f b6 50 01          	movzx  edx,BYTE PTR [rax+0x1]
  669929:	48 8b 45 e0          	mov    rax,QWORD PTR [rbp-0x20]
  66992d:	0f b6 40 02          	movzx  eax,BYTE PTR [rax+0x2]
  669931:	38 c2                	cmp    dl,al
  669933:	74 60                	je     669995
  669935:	48 8b 05 8c 4b 82 01 	mov    rax,QWORD PTR [rip+0x1824b8c]        # 1e8e4c8
  66993c:	48 8b 80 e0 a9 12 00 	mov    rax,QWORD PTR [rax+0x12a9e0]
  669943:	8b 55 d4             	mov    edx,DWORD PTR [rbp-0x2c]
  669946:	89 d6                	mov    esi,edx
  669948:	48 89 c7             	mov    rdi,rax
  66994b:	e8 ec b5 e6 ff       	call   4d4f3c
  669950:	48 89 45 e8          	mov    QWORD PTR [rbp-0x18],rax
  669954:	48 83 7d e8 00       	cmp    QWORD PTR [rbp-0x18],0x0
  669959:	74 3b                	je     669996
  66995b:	48 8b 45 e0          	mov    rax,QWORD PTR [rbp-0x20]
  66995f:	8b 48 03             	mov    ecx,DWORD PTR [rax+0x3]
  669962:	48 8b 45 e0          	mov    rax,QWORD PTR [rbp-0x20]
  669966:	0f b6 40 02          	movzx  eax,BYTE PTR [rax+0x2]
  66996a:	0f b6 d0             	movzx  edx,al
  66996d:	48 8b 45 e0          	mov    rax,QWORD PTR [rbp-0x20]
  669971:	0f b6 40 01          	movzx  eax,BYTE PTR [rax+0x1]
  669975:	0f b6 c0             	movzx  eax,al
  669978:	48 8b 5d e8          	mov    rbx,QWORD PTR [rbp-0x18]
  66997c:	48 81 c3 a8 03 00 00 	add    rbx,0x3a8
  669983:	89 c6                	mov    esi,eax
  669985:	48 89 df             	mov    rdi,rbx
  669988:	e8 6f c9 0f 00       	call   7662fc
  66998d:	eb 07                	jmp    669996
  66998f:	90                   	nop
  669990:	eb 04                	jmp    669996
  669992:	90                   	nop
  669993:	eb 01                	jmp    669996
  669995:	90                   	nop
  669996:	48 83 c4 38          	add    rsp,0x38
  66999a:	5b                   	pop    rbx
  66999b:	c9                   	leave
  66999c:	c3                   	ret
