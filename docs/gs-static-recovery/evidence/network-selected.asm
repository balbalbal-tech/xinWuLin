
# ARCHIVE ENTRY: gs-architecture-static-20261003/evidence/network-func-10c8250.asm
; EH range 0x10c8250..0x10c8290, symbol unnamed
 10c8250:	push   rbx
 10c8251:	sub    rsp,0x10
 10c8255:	call   0x10c8330
 10c825a:	mov    rdi,QWORD PTR [rip+0xdc1d47]        # 0x1e89fa8 ; reloc _cgoexp_6e3363a203b0_Arbiter_Detect @ 0x1334880
 10c8261:	mov    rbx,rax
 10c8264:	mov    rsi,rsp
 10c8267:	mov    rcx,rax
 10c826a:	mov    edx,0x8
 10c826f:	call   0x1201ef0
 10c8274:	mov    rdi,rbx
 10c8277:	call   0x10c82f0
 10c827c:	movzx  eax,BYTE PTR [rsp]
 10c8280:	add    rsp,0x10
 10c8284:	pop    rbx
 10c8285:	ret
 10c8286:	cs nop WORD PTR [rax+rax*1+0x0]


# ARCHIVE ENTRY: gs-architecture-static-20261003/evidence/network-func-453868.asm
; EH range 0x453868..0x453f28, symbol unnamed
  453868:	push   rbp
  453869:	mov    rbp,rsp
  45386c:	push   r14
  45386e:	push   r13
  453870:	push   r12
  453872:	push   rbx
  453873:	sub    rsp,0x100
  45387a:	mov    QWORD PTR [rbp-0xd8],rdi
  453881:	mov    edi,0x1f5b8c0
  453886:	call   0x45b726
  45388b:	lea    rdx,[rbp-0x80]
  45388f:	mov    eax,0x0
  453894:	mov    ecx,0x5
  453899:	mov    rdi,rdx
  45389c:	rep stos QWORD PTR es:[rdi],rax
  45389f:	mov    rdx,rdi
  4538a2:	mov    DWORD PTR [rdx],eax
  4538a4:	add    rdx,0x4
  4538a8:	call   0x44add8
  4538ad:	mov    DWORD PTR [rbp-0x48],eax
  4538b0:	mov    rax,QWORD PTR [rbp-0xd8]
  4538b7:	mov    rax,QWORD PTR [rax+0x80]
  4538be:	lea    rdx,[rbp-0x4c]
  4538c2:	mov    rsi,rdx
  4538c5:	mov    rdi,rax
  4538c8:	call   0x67b442
  4538cd:	mov    rdx,QWORD PTR [rbp-0xd8]
  4538d4:	mov    DWORD PTR [rdx+0x10],eax
  4538d7:	mov    eax,DWORD PTR [rbp-0x4c]
  4538da:	test   eax,eax
  4538dc:	je     0x4538f2
  4538de:	mov    edi,0x1f5b8c0
  4538e3:	call   0x45b74e
  4538e8:	mov    eax,0x0
  4538ed:	jmp    0x453f18
  4538f2:	call   0x44add8
  4538f7:	sub    eax,DWORD PTR [rbp-0x48]
  4538fa:	mov    DWORD PTR [rbp-0x7c],eax
  4538fd:	mov    rax,QWORD PTR [rbp-0xd8]
  453904:	mov    rdi,rax
  453907:	call   0x45414a
  45390c:	call   0x44add8
  453911:	sub    eax,DWORD PTR [rbp-0x48]
  453914:	mov    DWORD PTR [rbp-0x78],eax
  453917:	mov    rax,QWORD PTR [rbp-0xd8]
  45391e:	mov    rdi,rax
  453921:	call   0x4548a4
  453926:	call   0x44add8
  45392b:	sub    eax,DWORD PTR [rbp-0x48]
  45392e:	mov    DWORD PTR [rbp-0x74],eax
  453931:	mov    rax,QWORD PTR [rbp-0xd8]
  453938:	mov    rdi,rax
  45393b:	call   0x454428
  453940:	call   0x44add8
  453945:	sub    eax,DWORD PTR [rbp-0x48]
  453948:	mov    DWORD PTR [rbp-0x70],eax
  45394b:	mov    rax,QWORD PTR [rbp-0xd8]
  453952:	mov    rdi,rax
  453955:	call   0x454666
  45395a:	call   0x44add8
  45395f:	sub    eax,DWORD PTR [rbp-0x48]
  453962:	mov    DWORD PTR [rbp-0x6c],eax
  453965:	mov    rax,QWORD PTR [rbp-0xd8]
  45396c:	mov    eax,DWORD PTR [rax+0x10]
  45396f:	mov    esi,eax
  453971:	mov    edi,0x1f66120
  453976:	call   0x48ee6e
  45397b:	call   0x44add8
  453980:	sub    eax,DWORD PTR [rbp-0x48]
  453983:	mov    DWORD PTR [rbp-0x68],eax
  453986:	mov    rax,QWORD PTR [rbp-0xd8]
  45398d:	mov    eax,DWORD PTR [rax+0x10]
  453990:	mov    esi,eax
  453992:	mov    edi,0x1f64f80
  453997:	call   0x47f4c0
  45399c:	call   0x44add8
  4539a1:	sub    eax,DWORD PTR [rbp-0x48]
  4539a4:	mov    DWORD PTR [rbp-0x64],eax
  4539a7:	mov    edi,0x1f5de20
  4539ac:	call   0x45b776
  4539b1:	test   rax,rax
  4539b4:	setne  al
  4539b7:	test   al,al
  4539b9:	je     0x453a86
  4539bf:	mov    rax,QWORD PTR [rbp-0xd8]
  4539c6:	mov    ecx,DWORD PTR [rax+0x10]
  4539c9:	mov    edx,0x38e38e39
  4539ce:	mov    eax,ecx
  4539d0:	imul   edx
  4539d2:	sar    edx,0x2
  4539d5:	mov    eax,ecx
  4539d7:	sar    eax,0x1f
  4539da:	sub    edx,eax
  4539dc:	mov    eax,edx
  4539de:	shl    eax,0x3
  4539e1:	add    eax,edx
  4539e3:	add    eax,eax
  4539e5:	mov    edx,ecx
  4539e7:	sub    edx,eax
  4539e9:	imul   eax,edx,0xb4
  4539ef:	test   eax,eax
  4539f1:	jne    0x453a86
  4539f7:	mov    eax,DWORD PTR [rip+0x1b09063]        # 0x1f5ca60
  4539fd:	test   eax,eax
  4539ff:	jne    0x453a26
  453a01:	mov    edx,0x1f5ca60
  453a06:	mov    rax,QWORD PTR [rbp-0xd8]
  453a0d:	mov    rax,QWORD PTR [rax+0x80]
  453a14:	mov    ecx,0x0
  453a19:	mov    esi,0x14
  453a1e:	mov    rdi,rax
  453a21:	call   0x676a16
  453a26:	mov    BYTE PTR [rbp-0xd0],0x0
  453a2d:	mov    BYTE PTR [rbp-0xcf],0x31
  453a34:	lea    rax,[rbp-0xd0]
  453a3b:	add    rax,0x2
  453a3f:	mov    edx,0x40
  453a44:	mov    esi,0x1f5ca60
  453a49:	mov    rdi,rax
  453a4c:	call   0x44bfc8
  453a51:	mov    rax,QWORD PTR [rbp-0xd8]
  453a58:	mov    rax,QWORD PTR [rax+0x80]
  453a5f:	mov    rdi,rax
  453a62:	call   0x673e60
  453a67:	mov    DWORD PTR [rbp-0x8e],eax
  453a6d:	lea    rax,[rbp-0xd0]
  453a74:	mov    edx,0x46
  453a79:	mov    rsi,rax
  453a7c:	mov    edi,0x1f5de20
  453a81:	call   0x4956a8
  453a86:	call   0x44add8
  453a8b:	sub    eax,DWORD PTR [rbp-0x48]
  453a8e:	mov    DWORD PTR [rbp-0x60],eax
  453a91:	mov    rax,QWORD PTR [rbp-0xd8]
  453a98:	mov    rdi,rax
  453a9b:	call   0x453f28
  453aa0:	call   0x44add8
  453aa5:	sub    eax,DWORD PTR [rbp-0x48]
  453aa8:	mov    DWORD PTR [rbp-0x5c],eax
  453aab:	mov    rax,QWORD PTR [rbp-0xd8]
  453ab2:	mov    eax,DWORD PTR [rax+0x10]
  453ab5:	and    eax,0xf
  453ab8:	test   eax,eax
  453aba:	sete   al
  453abd:	movzx  eax,al
  453ac0:	mov    DWORD PTR [rbp-0x44],eax
  453ac3:	mov    DWORD PTR [rbp-0x3c],0x0
  453aca:	jmp    0x453df8
  453acf:	mov    eax,DWORD PTR [rbp-0x3c]
  453ad2:	mov    esi,eax
  453ad4:	mov    edi,0x1f65800
  453ad9:	call   0x49bae4
  453ade:	mov    DWORD PTR [rbp-0x38],eax
  453ae1:	cmp    DWORD PTR [rbp-0x38],0x0
  453ae5:	jle    0x453c7b
  453aeb:	mov    eax,DWORD PTR [rbp-0x3c]
  453aee:	mov    esi,eax
  453af0:	mov    edi,0x1f65800
  453af5:	call   0x49bae4
  453afa:	mov    rdx,QWORD PTR [rbp-0xd8]
  453b01:	mov    edx,DWORD PTR [rdx+0x10]
  453b04:	cmp    eax,edx
  453b06:	setl   al
  453b09:	test   al,al
  453b0b:	je     0x453c7b
  453b11:	mov    eax,DWORD PTR [rbp-0x3c]
  453b14:	mov    esi,eax
  453b16:	mov    edi,0x1f65800
  453b1b:	call   0x49bb9c
  453b20:	mov    DWORD PTR [rbp-0x34],eax
  453b23:	mov    eax,DWORD PTR [rbp-0x3c]
  453b26:	mov    esi,eax
  453b28:	mov    edi,0x1f65800
  453b2d:	call   0x49bbca
  453b32:	mov    DWORD PTR [rbp-0x30],eax
  453b35:	cmp    DWORD PTR [rbp-0x34],0x0
  453b39:	jne    0x453b63
  453b3b:	mov    eax,DWORD PTR [rbp-0x3c]
  453b3e:	mov    esi,eax
  453b40:	mov    edi,0x1f65800
  453b45:	call   0x48637e
  453b4a:	mov    rdx,rax
  453b4d:	mov    esi,0x1357208
  453b52:	mov    edi,0x6
  453b57:	mov    eax,0x0
  453b5c:	call   0xf6029c
  453b61:	jmp    0x453bb7
  453b63:	cmp    DWORD PTR [rbp-0x34],0x1
  453b67:	jne    0x453b91
  453b69:	mov    eax,DWORD PTR [rbp-0x3c]
  453b6c:	mov    esi,eax
  453b6e:	mov    edi,0x1f65800
  453b73:	call   0x48637e
  453b78:	mov    rdx,rax
  453b7b:	mov    esi,0x1357240
  453b80:	mov    edi,0x6
  453b85:	mov    eax,0x0
  453b8a:	call   0xf6029c
  453b8f:	jmp    0x453bb7
  453b91:	mov    eax,DWORD PTR [rbp-0x3c]
  453b94:	mov    esi,eax
  453b96:	mov    edi,0x1f65800
  453b9b:	call   0x48637e
  453ba0:	mov    rdx,rax
  453ba3:	mov    esi,0x1357280
  453ba8:	mov    edi,0x6
  453bad:	mov    eax,0x0
  453bb2:	call   0xf6029c
  453bb7:	mov    eax,DWORD PTR [rbp-0x3c]
  453bba:	mov    esi,eax
  453bbc:	mov    edi,0x1f65800
  453bc1:	call   0x45b788
  453bc6:	mov    DWORD PTR [rbp-0x2c],eax
  453bc9:	cmp    DWORD PTR [rbp-0x2c],0x0
  453bcd:	jle    0x453c3a
  453bcf:	mov    BYTE PTR [rbp-0xd0],0x0
  453bd6:	mov    eax,DWORD PTR [rbp-0x2c]
  453bd9:	movsxd rcx,eax
  453bdc:	lea    rdx,[rbp-0xd0]
  453be3:	mov    rax,QWORD PTR [rbp-0xd8]
  453bea:	mov    rax,QWORD PTR [rax+0x80]
  453bf1:	mov    esi,0x0
  453bf6:	mov    rdi,rax
  453bf9:	call   0x675556
  453bfe:	mov    eax,DWORD PTR [rbp-0x3c]
  453c01:	mov    esi,eax
  453c03:	mov    edi,0x1f65800
  453c08:	call   0x49bbca
  453c0d:	mov    ebx,eax
  453c0f:	lea    rcx,[rbp-0xd0]
  453c16:	mov    edx,DWORD PTR [rbp-0x3c]
  453c19:	mov    eax,DWORD PTR [rbp-0x2c]
  453c1c:	mov    r9d,ebx
  453c1f:	mov    r8,rcx
  453c22:	mov    ecx,edx
  453c24:	mov    edx,eax
  453c26:	mov    esi,0x13572b8
  453c2b:	mov    edi,0x6
  453c30:	mov    eax,0x0
  453c35:	call   0xf6029c
  453c3a:	mov    eax,DWORD PTR [rbp-0x3c]
  453c3d:	mov    edx,0x1
  453c42:	mov    esi,eax
  453c44:	mov    edi,0x1f65800
  453c49:	call   0x49bce0
  453c4e:	mov    eax,DWORD PTR [rbp-0x3c]
  453c51:	mov    ecx,eax
  453c53:	mov    edx,0x1357c93
  453c58:	mov    esi,0x1357300
  453c5d:	mov    edi,0x7
  453c62:	mov    eax,0x0
  453c67:	call   0xf6029c
  453c6c:	mov    eax,DWORD PTR [rbp-0x3c]
  453c6f:	mov    esi,eax
  453c71:	mov    edi,0x1f65800
  453c76:	call   0x4863e4
  453c7b:	mov    eax,DWORD PTR [rbp-0x3c]
  453c7e:	mov    esi,eax
  453c80:	mov    edi,0x1f65800
  453c85:	call   0x45b788
  453c8a:	test   eax,eax
  453c8c:	setg   al
  453c8f:	test   al,al
  453c91:	je     0x453df4
  453c97:	mov    rax,QWORD PTR [rbp-0xd8]
  453c9e:	mov    rax,QWORD PTR [rax+0x80]
  453ca5:	test   rax,rax
  453ca8:	je     0x453ddf
  453cae:	mov    eax,DWORD PTR [rbp-0x3c]
  453cb1:	mov    esi,eax
  453cb3:	mov    edi,0x1f65800
  453cb8:	call   0x45b788
  453cbd:	movsxd rdx,eax
  453cc0:	mov    rax,QWORD PTR [rbp-0xd8]
  453cc7:	mov    rax,QWORD PTR [rax+0x80]
  453cce:	mov    ecx,0x0
  453cd3:	mov    esi,0x4
  453cd8:	mov    rdi,rax
  453cdb:	call   0x675556
  453ce0:	mov    DWORD PTR [rbp-0x28],eax
  453ce3:	cmp    DWORD PTR [rbp-0x28],0xffffffff
  453ce7:	je     0x453cf5
  453ce9:	mov    eax,DWORD PTR [rbp-0x28]
  453cec:	cmp    eax,DWORD PTR [rbp-0x3c]
  453cef:	je     0x453ddf
  453cf5:	mov    eax,DWORD PTR [rbp-0x3c]
  453cf8:	mov    esi,eax
  453cfa:	mov    edi,0x1f65800
  453cff:	call   0x49bb6e
  453d04:	test   eax,eax
  453d06:	setg   al
  453d09:	test   al,al
  453d0b:	je     0x453d21
  453d0d:	mov    eax,DWORD PTR [rbp-0x3c]
  453d10:	mov    esi,eax
  453d12:	mov    edi,0x1f65800
  453d17:	call   0x49be4e
  453d1c:	jmp    0x453ddf
  453d21:	mov    eax,DWORD PTR [rbp-0x3c]
  453d24:	mov    edx,0x1
  453d29:	mov    esi,eax
  453d2b:	mov    edi,0x1f65800
  453d30:	call   0x49bce0
  453d35:	mov    QWORD PTR [rbp-0xd0],0x0
  453d40:	mov    QWORD PTR [rbp-0xc8],0x0
  453d4b:	mov    QWORD PTR [rbp-0xc0],0x0
  453d56:	mov    QWORD PTR [rbp-0xb8],0x0
  453d61:	mov    eax,DWORD PTR [rbp-0x3c]
  453d64:	mov    esi,eax
  453d66:	mov    edi,0x1f65800
  453d6b:	call   0x45b788
  453d70:	test   eax,eax
  453d72:	setg   al
  453d75:	test   al,al
  453d77:	je     0x453dad
  453d79:	mov    eax,DWORD PTR [rbp-0x3c]
  453d7c:	mov    esi,eax
  453d7e:	mov    edi,0x1f65800
  453d83:	call   0x45b788
  453d88:	movsxd rcx,eax
  453d8b:	lea    rdx,[rbp-0xd0]
  453d92:	mov    rax,QWORD PTR [rbp-0xd8]
  453d99:	mov    rax,QWORD PTR [rax+0x80]
  453da0:	mov    esi,0x0
  453da5:	mov    rdi,rax
  453da8:	call   0x675556
  453dad:	mov    edx,DWORD PTR [rbp-0x3c]
  453db0:	lea    rax,[rbp-0xd0]
  453db7:	mov    ecx,edx
  453db9:	mov    rdx,rax
  453dbc:	mov    esi,0x1357328
  453dc1:	mov    edi,0x3
  453dc6:	mov    eax,0x0
  453dcb:	call   0xf6029c
  453dd0:	mov    eax,DWORD PTR [rbp-0x3c]
  453dd3:	mov    esi,eax
  453dd5:	mov    edi,0x1f65800
  453dda:	call   0x4863e4
  453ddf:	cmp    DWORD PTR [rbp-0x44],0x0
  453de3:	je     0x453df4
  453de5:	mov    eax,DWORD PTR [rbp-0x3c]
  453de8:	mov    esi,eax
  453dea:	mov    edi,0x1f65800
  453def:	call   0x49bd48
  453df4:	add    DWORD PTR [rbp-0x3c],0x1
  453df8:	mov    rax,QWORD PTR [rbp-0xd8]
  453dff:	mov    eax,DWORD PTR [rax+0x8]
  453e02:	cmp    eax,DWORD PTR [rbp-0x3c]
  453e05:	setg   al
  453e08:	test   al,al
  453e0a:	jne    0x453acf
  453e10:	mov    rax,QWORD PTR [rbp-0xd8]
  453e17:	mov    eax,DWORD PTR [rax+0x10]
  453e1a:	and    eax,0x1
  453e1d:	test   al,al
  453e1f:	je     0x453e30
  453e21:	mov    esi,0xffffffff
  453e26:	mov    edi,0x1f65800
  453e2b:	call   0x48643c
  453e30:	call   0x44add8
  453e35:	sub    eax,DWORD PTR [rbp-0x48]
  453e38:	mov    DWORD PTR [rbp-0x58],eax
  453e3b:	call   0x44add8
  453e40:	mov    DWORD PTR [rbp-0x40],eax
  453e43:	mov    eax,DWORD PTR [rbp-0x48]
  453e46:	mov    edx,DWORD PTR [rbp-0x40]
  453e49:	mov    ecx,edx
  453e4b:	sub    ecx,eax
  453e4d:	mov    eax,ecx
  453e4f:	cmp    eax,0xf4240
  453e54:	jbe    0x453f09
  453e5a:	mov    DWORD PTR [rbp-0x24],0xa
  453e61:	jmp    0x453e88
  453e63:	mov    ecx,DWORD PTR [rbp-0x24]
  453e66:	mov    eax,DWORD PTR [rbp-0x24]
  453e69:	cdqe
  453e6b:	mov    edx,DWORD PTR [rbp+rax*4-0x80]
  453e6f:	mov    eax,DWORD PTR [rbp-0x24]
  453e72:	sub    eax,0x1
  453e75:	cdqe
  453e77:	mov    eax,DWORD PTR [rbp+rax*4-0x80]
  453e7b:	sub    edx,eax
  453e7d:	movsxd rax,ecx
  453e80:	mov    DWORD PTR [rbp+rax*4-0x80],edx
  453e84:	sub    DWORD PTR [rbp-0x24],0x1
  453e88:	cmp    DWORD PTR [rbp-0x24],0x0
  453e8c:	setg   al
  453e8f:	test   al,al
  453e91:	jne    0x453e63
  453e93:	mov    r9d,DWORD PTR [rbp-0x58]
  453e97:	mov    r8d,DWORD PTR [rbp-0x5c]
  453e9b:	mov    edi,DWORD PTR [rbp-0x60]
  453e9e:	mov    esi,DWORD PTR [rbp-0x64]
  453ea1:	mov    ebx,DWORD PTR [rbp-0x68]
  453ea4:	mov    ecx,DWORD PTR [rbp-0x6c]
  453ea7:	mov    edx,DWORD PTR [rbp-0x70]
  453eaa:	mov    eax,DWORD PTR [rbp-0x74]
  453ead:	mov    r12d,DWORD PTR [rbp-0x78]
  453eb1:	mov    r11d,DWORD PTR [rbp-0x7c]
  453eb5:	mov    r10d,DWORD PTR [rbp-0x48]
  453eb9:	mov    r13d,DWORD PTR [rbp-0x40]
  453ebd:	mov    r14d,r13d
  453ec0:	sub    r14d,r10d
  453ec3:	mov    r10d,r14d
  453ec6:	mov    DWORD PTR [rsp+0x38],r9d
  453ecb:	mov    DWORD PTR [rsp+0x30],r8d
  453ed0:	mov    DWORD PTR [rsp+0x28],edi
  453ed4:	mov    DWORD PTR [rsp+0x20],esi
  453ed8:	mov    DWORD PTR [rsp+0x18],ebx
  453edc:	mov    DWORD PTR [rsp+0x10],ecx
  453ee0:	mov    DWORD PTR [rsp+0x8],edx
  453ee4:	mov    DWORD PTR [rsp],eax
  453ee7:	mov    r9d,r12d
  453eea:	mov    r8d,r11d
  453eed:	mov    ecx,r10d
  453ef0:	mov    edx,0x1357366
  453ef5:	mov    esi,0x1357388
  453efa:	mov    edi,0x4
  453eff:	mov    eax,0x0
  453f04:	call   0xf6029c
  453f09:	mov    edi,0x1f5b8c0
  453f0e:	call   0x45b74e
  453f13:	mov    eax,0x1
  453f18:	add    rsp,0x100
  453f1f:	pop    rbx
  453f20:	pop    r12
  453f22:	pop    r13
  453f24:	pop    r14
  453f26:	leave
  453f27:	ret


# ARCHIVE ENTRY: gs-architecture-static-20261003/evidence/network-func-45b788.asm
; EH range 0x45b788..0x45b7b6, symbol unnamed
  45b788:	push   rbp
  45b789:	mov    rbp,rsp
  45b78c:	mov    QWORD PTR [rbp-0x8],rdi
  45b790:	mov    DWORD PTR [rbp-0xc],esi
  45b793:	mov    rax,QWORD PTR [rbp-0x8]
  45b797:	mov    rdx,QWORD PTR [rax]
  45b79a:	mov    eax,DWORD PTR [rbp-0xc]
  45b79d:	cdqe
  45b79f:	shl    rax,0x3
  45b7a3:	mov    rcx,rax
  45b7a6:	shl    rcx,0x4
  45b7aa:	add    rax,rcx
  45b7ad:	lea    rax,[rdx+rax*1]
  45b7b1:	mov    eax,DWORD PTR [rax+0x5c]
  45b7b4:	leave
  45b7b5:	ret


# ARCHIVE ENTRY: gs-architecture-static-20261003/evidence/network-func-4709de.asm
; EH range 0x4709de..0x47129c, symbol unnamed
  4709de:	push   rbp
  4709df:	mov    rbp,rsp
  4709e2:	push   r13
  4709e4:	push   r12
  4709e6:	push   rbx
  4709e7:	sub    rsp,0x4e8
  4709ee:	mov    QWORD PTR [rbp-0x4d8],rdi
  4709f5:	mov    QWORD PTR [rbp-0x4e0],rsi
  4709fc:	mov    QWORD PTR [rbp-0x4e8],rdx
  470a03:	mov    rax,QWORD PTR [rbp-0x4e0]
  470a0a:	mov    QWORD PTR [rbp-0x90],rax
  470a11:	lea    rax,[rbp-0x4d0]
  470a18:	mov    QWORD PTR [rbp-0x88],rax
  470a1f:	mov    rax,QWORD PTR [rbp-0x90]
  470a26:	mov    edx,DWORD PTR [rax+0x2]
  470a29:	mov    rax,QWORD PTR [rbp-0x88]
  470a30:	mov    DWORD PTR [rax+0x2],edx
  470a33:	mov    rax,QWORD PTR [rbp-0x90]
  470a3a:	mov    edx,DWORD PTR [rax+0x6]
  470a3d:	mov    rax,QWORD PTR [rbp-0x88]
  470a44:	mov    DWORD PTR [rax+0x6],edx
  470a47:	mov    rax,QWORD PTR [rbp-0x88]
  470a4e:	mov    DWORD PTR [rax+0xa],0x0
  470a55:	mov    rax,QWORD PTR [rbp-0x88]
  470a5c:	mov    DWORD PTR [rax+0xe],0x0
  470a63:	mov    rax,QWORD PTR [rbp-0x4d8]
  470a6a:	mov    rax,QWORD PTR [rax+0x10]
  470a6e:	lea    rdx,[rbp-0xa0]
  470a75:	mov    rsi,rdx
  470a78:	mov    rdi,rax
  470a7b:	call   0x673eda
  470a80:	mov    edi,0x1f5b900
  470a85:	call   0x4772f6
  470a8a:	cmp    eax,0xb3
  470a8f:	jle    0x470ace
  470a91:	mov    rax,QWORD PTR [rbp-0x4e8]
  470a98:	mov    edx,eax
  470a9a:	lea    rcx,[rbp-0x94]
  470aa1:	mov    rbx,QWORD PTR [rbp-0x90]
  470aa8:	mov    rax,QWORD PTR [rbp-0x4d8]
  470aaf:	mov    rsi,rbx
  470ab2:	mov    rdi,rax
  470ab5:	call   0x47156a
  470aba:	test   eax,eax
  470abc:	je     0x470ace
  470abe:	mov    edx,DWORD PTR [rbp-0x9c]
  470ac4:	mov    eax,DWORD PTR [rip+0x1aeae3e]        # 0x1f5b908
  470aca:	cmp    edx,eax
  470acc:	jl     0x470ad5
  470ace:	mov    eax,0x1
  470ad3:	jmp    0x470ada
  470ad5:	mov    eax,0x0
  470ada:	test   al,al
  470adc:	je     0x470bc8
  470ae2:	mov    edi,0x1f5b900
  470ae7:	call   0x4772f6
  470aec:	cmp    eax,0xb3
  470af1:	setle  al
  470af4:	test   al,al
  470af6:	je     0x470b1f
  470af8:	mov    edi,0x1f5b900
  470afd:	call   0x4772f6
  470b02:	mov    ecx,0xb4
  470b07:	mov    edx,eax
  470b09:	mov    esi,0x13596d0
  470b0e:	mov    edi,0x4
  470b13:	mov    eax,0x0
  470b18:	call   0xf6029c
  470b1d:	jmp    0x470b53
  470b1f:	mov    edx,DWORD PTR [rbp-0x9c]
  470b25:	mov    eax,DWORD PTR [rip+0x1aeaddd]        # 0x1f5b908
  470b2b:	cmp    edx,eax
  470b2d:	jl     0x470b53
  470b2f:	mov    edx,DWORD PTR [rip+0x1aeadd3]        # 0x1f5b908
  470b35:	mov    eax,DWORD PTR [rbp-0x9c]
  470b3b:	mov    ecx,edx
  470b3d:	mov    edx,eax
  470b3f:	mov    esi,0x1359718
  470b44:	mov    edi,0x4
  470b49:	mov    eax,0x0
  470b4e:	call   0xf6029c
  470b53:	mov    rax,QWORD PTR [rbp-0x88]
  470b5a:	mov    BYTE PTR [rax],0x1
  470b5d:	mov    rax,QWORD PTR [rbp-0x88]
  470b64:	mov    BYTE PTR [rax+0x1],0x23
  470b68:	mov    rax,QWORD PTR [rbp-0x4e8]
  470b6f:	mov    edx,eax
  470b71:	mov    rax,QWORD PTR [rbp-0x88]
  470b78:	mov    WORD PTR [rax+0x12],dx
  470b7c:	mov    rdx,QWORD PTR [rbp-0x4e8]
  470b83:	mov    rax,QWORD PTR [rbp-0x4e0]
  470b8a:	lea    rcx,[rbp-0x4d0]
  470b91:	add    rcx,0x14
  470b95:	mov    rsi,rax
  470b98:	mov    rdi,rcx
  470b9b:	call   0x44bfc8
  470ba0:	mov    rax,QWORD PTR [rbp-0x4e8]
  470ba7:	lea    edx,[rax+0x14]
  470baa:	mov    rax,QWORD PTR [rbp-0x4d8]
  470bb1:	mov    rcx,QWORD PTR [rbp-0x88]
  470bb8:	mov    rsi,rcx
  470bbb:	mov    rdi,rax
  470bbe:	call   0x4956a8
  470bc3:	jmp    0x47128e
  470bc8:	mov    rax,QWORD PTR [rbp-0x88]
  470bcf:	mov    BYTE PTR [rax],0x1
  470bd2:	mov    rax,QWORD PTR [rbp-0x88]
  470bd9:	mov    BYTE PTR [rax+0x1],0x21
  470bdd:	mov    rax,QWORD PTR [rbp-0x90]
  470be4:	movzx  edx,WORD PTR [rax+0x12]
  470be8:	mov    rax,QWORD PTR [rbp-0x88]
  470bef:	mov    WORD PTR [rax+0x12],dx
  470bf3:	mov    rax,QWORD PTR [rbp-0x90]
  470bfa:	movzx  eax,WORD PTR [rax+0xe]
  470bfe:	movzx  eax,ax
  470c01:	cmp    eax,0x2
  470c04:	je     0x470c15
  470c06:	cmp    eax,0x3
  470c09:	je     0x470c81
  470c0b:	cmp    eax,0x1
  470c0e:	je     0x470c81
  470c10:	jmp    0x47128e
  470c15:	mov    rax,QWORD PTR [rbp-0x88]
  470c1c:	movzx  eax,WORD PTR [rax+0x12]
  470c20:	movzx  edx,ax
  470c23:	mov    rax,QWORD PTR [rbp-0x90]
  470c2a:	movzx  eax,WORD PTR [rax+0x10]
  470c2e:	movzx  eax,ax
  470c31:	add    rax,0x14
  470c35:	add    rax,QWORD PTR [rbp-0x4e0]
  470c3c:	lea    rcx,[rbp-0x4d0]
  470c43:	add    rcx,0x14
  470c47:	mov    rsi,rax
  470c4a:	mov    rdi,rcx
  470c4d:	call   0x44bfc8
  470c52:	mov    rax,QWORD PTR [rbp-0x88]
  470c59:	movzx  eax,WORD PTR [rax+0x12]
  470c5d:	movzx  eax,ax
  470c60:	lea    edx,[rax+0x14]
  470c63:	mov    rax,QWORD PTR [rbp-0x4d8]
  470c6a:	mov    rcx,QWORD PTR [rbp-0x88]
  470c71:	mov    rsi,rcx
  470c74:	mov    rdi,rax
  470c77:	call   0x4956a8
  470c7c:	jmp    0x47128e
  470c81:	mov    rax,QWORD PTR [rbp-0x90]
  470c88:	movzx  eax,WORD PTR [rax+0x10]
  470c8c:	movzx  eax,ax
  470c8f:	add    rax,0x14
  470c93:	add    rax,QWORD PTR [rbp-0x4e0]
  470c9a:	mov    QWORD PTR [rbp-0x80],rax
  470c9e:	mov    rax,QWORD PTR [rbp-0x80]
  470ca2:	movzx  eax,BYTE PTR [rax]
  470ca5:	test   al,al
  470ca7:	je     0x470d0b
  470ca9:	mov    rax,QWORD PTR [rbp-0x90]
  470cb0:	movzx  eax,WORD PTR [rax+0x12]
  470cb4:	movzx  r12d,ax
  470cb8:	mov    r13,QWORD PTR [rbp-0x80]
  470cbc:	mov    eax,DWORD PTR [rbp-0x94]
  470cc2:	mov    esi,eax
  470cc4:	mov    edi,0x1f65800
  470cc9:	call   0x45b788
  470cce:	mov    ebx,eax
  470cd0:	mov    rax,QWORD PTR [rbp-0x90]
  470cd7:	mov    ecx,DWORD PTR [rax+0x6]
  470cda:	mov    rax,QWORD PTR [rbp-0x90]
  470ce1:	mov    edx,DWORD PTR [rax+0x2]
  470ce4:	mov    rax,QWORD PTR [rbp-0x4d8]
  470ceb:	mov    rax,QWORD PTR [rax+0x10]
  470cef:	mov    DWORD PTR [rsp],r12d
  470cf3:	mov    r9,r13
  470cf6:	mov    r8d,ebx
  470cf9:	mov    esi,0x46bf5c
  470cfe:	mov    rdi,rax
  470d01:	call   0x675074
  470d06:	jmp    0x47128e
  470d0b:	mov    rdx,QWORD PTR [rbp-0x90]
  470d12:	mov    rax,QWORD PTR [rbp-0x90]
  470d19:	movzx  eax,WORD PTR [rax+0x10]
  470d1d:	movzx  eax,ax
  470d20:	add    rax,0x14
  470d24:	lea    rax,[rdx+rax*1]
  470d28:	mov    QWORD PTR [rbp-0x78],rax
  470d2c:	mov    rax,QWORD PTR [rbp-0x78]
  470d30:	movzx  eax,BYTE PTR [rax+0x1]
  470d34:	movzx  eax,al
  470d37:	sub    eax,0x37
  470d3a:	cmp    eax,0x1e
  470d3d:	ja     0x4710fd
  470d43:	mov    eax,eax
  470d45:	mov    rax,QWORD PTR [rax*8+0x1359758]
  470d4d:	jmp    rax
  470d4f:	mov    rax,QWORD PTR [rbp-0x78]
  470d53:	mov    QWORD PTR [rbp-0x70],rax
  470d57:	mov    DWORD PTR [rbp-0x68],0x0
  470d5e:	mov    DWORD PTR [rbp-0xa4],0x0
  470d68:	mov    DWORD PTR [rbp-0x64],0x0
  470d6f:	lea    rcx,[rbp-0xa4]
  470d76:	mov    rax,QWORD PTR [rbp-0x70]
  470d7a:	add    rax,0xa
  470d7e:	mov    rdx,rax
  470d81:	mov    rax,QWORD PTR [rbp-0x4d8]
  470d88:	mov    rax,QWORD PTR [rax+0x10]
  470d8c:	mov    esi,0x3b
  470d91:	mov    rdi,rax
  470d94:	call   0x675556
  470d99:	mov    DWORD PTR [rbp-0x68],eax
  470d9c:	mov    eax,DWORD PTR [rbp-0xa4]
  470da2:	sar    eax,0x10
  470da5:	mov    DWORD PTR [rbp-0x64],eax
  470da8:	mov    eax,DWORD PTR [rbp-0xa4]
  470dae:	and    eax,0xffff
  470db3:	mov    DWORD PTR [rbp-0xa4],eax
  470db9:	mov    rax,QWORD PTR [rbp-0x88]
  470dc0:	mov    BYTE PTR [rax],0x1
  470dc3:	mov    rax,QWORD PTR [rbp-0x88]
  470dca:	mov    BYTE PTR [rax+0x1],0x21
  470dce:	mov    rax,QWORD PTR [rbp-0x90]
  470dd5:	movzx  edx,WORD PTR [rax+0x12]
  470dd9:	mov    rax,QWORD PTR [rbp-0x88]
  470de0:	mov    WORD PTR [rax+0x12],dx
  470de4:	mov    rax,QWORD PTR [rbp-0x88]
  470deb:	add    rax,0x14
  470def:	mov    QWORD PTR [rbp-0x70],rax
  470df3:	mov    rcx,QWORD PTR [rbp-0x78]
  470df7:	mov    rax,QWORD PTR [rbp-0x70]
  470dfb:	mov    edx,0x2a
  470e00:	mov    rsi,rcx
  470e03:	mov    rdi,rax
  470e06:	call   0x44bfc8
  470e0b:	mov    edx,DWORD PTR [rbp-0x68]
  470e0e:	mov    rax,QWORD PTR [rbp-0x70]
  470e12:	mov    DWORD PTR [rax+0xa],edx
  470e15:	mov    eax,DWORD PTR [rbp-0xa4]
  470e1b:	mov    edx,eax
  470e1d:	mov    rax,QWORD PTR [rbp-0x70]
  470e21:	mov    DWORD PTR [rax+0xe],edx
  470e24:	mov    edx,DWORD PTR [rbp-0x64]
  470e27:	mov    rax,QWORD PTR [rbp-0x70]
  470e2b:	mov    DWORD PTR [rax+0x12],edx
  470e2e:	mov    rax,QWORD PTR [rbp-0x88]
  470e35:	movzx  eax,WORD PTR [rax+0x12]
  470e39:	movzx  eax,ax
  470e3c:	lea    edx,[rax+0x14]
  470e3f:	mov    rax,QWORD PTR [rbp-0x4d8]
  470e46:	mov    rcx,QWORD PTR [rbp-0x88]
  470e4d:	mov    rsi,rcx
  470e50:	mov    rdi,rax
  470e53:	call   0x4956a8
  470e58:	jmp    0x471176
  470e5d:	mov    rax,QWORD PTR [rbp-0x78]
  470e61:	mov    QWORD PTR [rbp-0x60],rax
  470e65:	lea    rcx,[rbp-0xa8]
  470e6c:	mov    rax,QWORD PTR [rbp-0x60]
  470e70:	add    rax,0x2
  470e74:	mov    rdx,rax
  470e77:	mov    rax,QWORD PTR [rbp-0x4d8]
  470e7e:	mov    rax,QWORD PTR [rax+0x10]
  470e82:	mov    esi,0x3b
  470e87:	mov    rdi,rax
  470e8a:	call   0x675556
  470e8f:	mov    DWORD PTR [rbp-0x58],eax
  470e92:	mov    eax,DWORD PTR [rbp-0xa8]
  470e98:	shr    eax,0x10
  470e9b:	mov    DWORD PTR [rbp-0x54],eax
  470e9e:	mov    eax,DWORD PTR [rbp-0xa8]
  470ea4:	and    eax,0xffff
  470ea9:	mov    DWORD PTR [rbp-0xa8],eax
  470eaf:	mov    rax,QWORD PTR [rbp-0x88]
  470eb6:	mov    BYTE PTR [rax],0x1
  470eb9:	mov    rax,QWORD PTR [rbp-0x88]
  470ec0:	mov    BYTE PTR [rax+0x1],0x21
  470ec4:	mov    rax,QWORD PTR [rbp-0x90]
  470ecb:	movzx  edx,WORD PTR [rax+0x12]
  470ecf:	mov    rax,QWORD PTR [rbp-0x88]
  470ed6:	mov    WORD PTR [rax+0x12],dx
  470eda:	mov    rax,QWORD PTR [rbp-0x88]
  470ee1:	add    rax,0x14
  470ee5:	mov    QWORD PTR [rbp-0x60],rax
  470ee9:	mov    rcx,QWORD PTR [rbp-0x78]
  470eed:	mov    rax,QWORD PTR [rbp-0x60]
  470ef1:	mov    edx,0x36
  470ef6:	mov    rsi,rcx
  470ef9:	mov    rdi,rax
  470efc:	call   0x44bfc8
  470f01:	mov    rax,QWORD PTR [rbp-0x60]
  470f05:	mov    edx,DWORD PTR [rbp-0x58]
  470f08:	mov    DWORD PTR [rax+0x22],edx
  470f0b:	mov    edx,DWORD PTR [rbp-0xa8]
  470f11:	mov    rax,QWORD PTR [rbp-0x60]
  470f15:	mov    DWORD PTR [rax+0x26],edx
  470f18:	mov    rax,QWORD PTR [rbp-0x60]
  470f1c:	mov    edx,DWORD PTR [rbp-0x54]
  470f1f:	mov    DWORD PTR [rax+0x2a],edx
  470f22:	mov    rax,QWORD PTR [rbp-0x88]
  470f29:	movzx  eax,WORD PTR [rax+0x12]
  470f2d:	movzx  eax,ax
  470f30:	lea    edx,[rax+0x14]
  470f33:	mov    rax,QWORD PTR [rbp-0x4d8]
  470f3a:	mov    rcx,QWORD PTR [rbp-0x88]
  470f41:	mov    rsi,rcx
  470f44:	mov    rdi,rax
  470f47:	call   0x4956a8
  470f4c:	jmp    0x471176
  470f51:	mov    rax,QWORD PTR [rbp-0x78]
  470f55:	mov    QWORD PTR [rbp-0x50],rax
  470f59:	mov    DWORD PTR [rbp-0x48],0x0
  470f60:	mov    DWORD PTR [rbp-0xac],0x0
  470f6a:	mov    DWORD PTR [rbp-0x44],0x0
  470f71:	lea    rcx,[rbp-0xac]
  470f78:	mov    rax,QWORD PTR [rbp-0x50]
  470f7c:	add    rax,0xa
  470f80:	mov    rdx,rax
  470f83:	mov    rax,QWORD PTR [rbp-0x4d8]
  470f8a:	mov    rax,QWORD PTR [rax+0x10]
  470f8e:	mov    esi,0x3b
  470f93:	mov    rdi,rax
  470f96:	call   0x675556
  470f9b:	mov    DWORD PTR [rbp-0x48],eax
  470f9e:	mov    eax,DWORD PTR [rbp-0xac]
  470fa4:	sar    eax,0x10
  470fa7:	mov    DWORD PTR [rbp-0x44],eax
  470faa:	mov    eax,DWORD PTR [rbp-0xac]
  470fb0:	and    eax,0xffff
  470fb5:	mov    DWORD PTR [rbp-0xac],eax
  470fbb:	mov    rax,QWORD PTR [rbp-0x88]
  470fc2:	mov    BYTE PTR [rax],0x1
  470fc5:	mov    rax,QWORD PTR [rbp-0x88]
  470fcc:	mov    BYTE PTR [rax+0x1],0x21
  470fd0:	mov    rax,QWORD PTR [rbp-0x90]
  470fd7:	movzx  edx,WORD PTR [rax+0x12]
  470fdb:	mov    rax,QWORD PTR [rbp-0x88]
  470fe2:	mov    WORD PTR [rax+0x12],dx
  470fe6:	mov    rax,QWORD PTR [rbp-0x88]
  470fed:	add    rax,0x14
  470ff1:	mov    QWORD PTR [rbp-0x50],rax
  470ff5:	mov    rax,QWORD PTR [rbp-0x90]
  470ffc:	movzx  eax,WORD PTR [rax+0x12]
  471000:	movzx  edx,ax
  471003:	mov    rcx,QWORD PTR [rbp-0x78]
  471007:	mov    rax,QWORD PTR [rbp-0x50]
  47100b:	mov    rsi,rcx
  47100e:	mov    rdi,rax
  471011:	call   0x44bfc8
  471016:	mov    rax,QWORD PTR [rbp-0x50]
  47101a:	lea    rdx,[rax+0xa]
  47101e:	lea    rax,[rbp-0xd0]
  471025:	mov    rsi,rdx
  471028:	mov    rdi,rax
  47102b:	call   0x44b3e8
  471030:	mov    edx,DWORD PTR [rbp-0x48]
  471033:	mov    rax,QWORD PTR [rbp-0x50]
  471037:	mov    DWORD PTR [rax+0xa],edx
  47103a:	mov    eax,DWORD PTR [rbp-0xac]
  471040:	mov    edx,eax
  471042:	mov    rax,QWORD PTR [rbp-0x50]
  471046:	mov    DWORD PTR [rax+0xe],edx
  471049:	mov    edx,DWORD PTR [rbp-0x44]
  47104c:	mov    rax,QWORD PTR [rbp-0x50]
  471050:	mov    DWORD PTR [rax+0x12],edx
  471053:	mov    rax,QWORD PTR [rbp-0x50]
  471057:	add    rax,0x16
  47105b:	mov    rcx,rax
  47105e:	lea    rdx,[rbp-0xd0]
  471065:	mov    rax,QWORD PTR [rbp-0x4d8]
  47106c:	mov    rax,QWORD PTR [rax+0x10]
  471070:	mov    esi,0x3c
  471075:	mov    rdi,rax
  471078:	call   0x675556
  47107d:	mov    rax,QWORD PTR [rbp-0x88]
  471084:	movzx  eax,WORD PTR [rax+0x12]
  471088:	movzx  eax,ax
  47108b:	lea    edx,[rax+0x14]
  47108e:	mov    rax,QWORD PTR [rbp-0x4d8]
  471095:	mov    rcx,QWORD PTR [rbp-0x88]
  47109c:	mov    rsi,rcx
  47109f:	mov    rdi,rax
  4710a2:	call   0x4956a8
  4710a7:	jmp    0x471176
  4710ac:	mov    rax,QWORD PTR [rbp-0x78]
  4710b0:	mov    QWORD PTR [rbp-0x40],rax
  4710b4:	mov    rdx,QWORD PTR [rbp-0x40]
  4710b8:	mov    rax,QWORD PTR [rip+0x1aea8c1]        # 0x1f5b980
  4710bf:	mov    ecx,0x0
  4710c4:	mov    esi,0x1a
  4710c9:	mov    rdi,rax
  4710cc:	call   0x676a16
  4710d1:	jmp    0x471176
  4710d6:	mov    rax,QWORD PTR [rbp-0x78]
  4710da:	mov    QWORD PTR [rbp-0x38],rax
  4710de:	mov    rdx,QWORD PTR [rbp-0x38]
  4710e2:	mov    rax,QWORD PTR [rip+0x1aea897]        # 0x1f5b980
  4710e9:	mov    ecx,0x0
  4710ee:	mov    esi,0x1b
  4710f3:	mov    rdi,rax
  4710f6:	call   0x676a16
  4710fb:	jmp    0x471176
  4710fd:	mov    rax,QWORD PTR [rbp-0x90]
  471104:	movzx  eax,WORD PTR [rax+0x12]
  471108:	movzx  edx,ax
  47110b:	mov    rcx,QWORD PTR [rbp-0x80]
  47110f:	mov    rax,QWORD PTR [rbp-0x4d8]
  471116:	mov    rax,QWORD PTR [rax+0x10]
  47111a:	mov    rsi,rcx
  47111d:	mov    rdi,rax
  471120:	call   0x67b834
  471125:	test   eax,eax
  471127:	setne  al
  47112a:	test   al,al
  47112c:	je     0x471176
  47112e:	mov    rax,QWORD PTR [rbp-0x90]
  471135:	movzx  eax,WORD PTR [rax+0x12]
  471139:	movzx  r13d,ax
  47113d:	mov    r12,QWORD PTR [rbp-0x80]
  471141:	mov    eax,DWORD PTR [rbp-0x94]
  471147:	mov    esi,eax
  471149:	mov    edi,0x1f65800
  47114e:	call   0x45b788
  471153:	mov    ebx,eax
  471155:	mov    rax,QWORD PTR [rbp-0x4d8]
  47115c:	mov    rax,QWORD PTR [rax+0x10]
  471160:	mov    r8d,0x0
  471166:	mov    ecx,r13d
  471169:	mov    rdx,r12
  47116c:	mov    esi,ebx
  47116e:	mov    rdi,rax
  471171:	call   0x674fc0
  471176:	mov    rax,QWORD PTR [rbp-0x78]
  47117a:	movzx  eax,BYTE PTR [rax]
  47117d:	cmp    al,0x37
  47117f:	jne    0x47128e
  471185:	mov    rax,QWORD PTR [rbp-0x78]
  471189:	mov    QWORD PTR [rbp-0x30],rax
  47118d:	mov    DWORD PTR [rbp-0x28],0x0
  471194:	mov    DWORD PTR [rbp-0xb0],0x0
  47119e:	mov    DWORD PTR [rbp-0x24],0x0
  4711a5:	lea    rcx,[rbp-0xb0]
  4711ac:	mov    rax,QWORD PTR [rbp-0x30]
  4711b0:	add    rax,0xa
  4711b4:	mov    rdx,rax
  4711b7:	mov    rax,QWORD PTR [rbp-0x4d8]
  4711be:	mov    rax,QWORD PTR [rax+0x10]
  4711c2:	mov    esi,0x3b
  4711c7:	mov    rdi,rax
  4711ca:	call   0x675556
  4711cf:	mov    DWORD PTR [rbp-0x28],eax
  4711d2:	mov    eax,DWORD PTR [rbp-0xb0]
  4711d8:	sar    eax,0x10
  4711db:	mov    DWORD PTR [rbp-0x24],eax
  4711de:	mov    eax,DWORD PTR [rbp-0xb0]
  4711e4:	and    eax,0xffff
  4711e9:	mov    DWORD PTR [rbp-0xb0],eax
  4711ef:	mov    rax,QWORD PTR [rbp-0x88]
  4711f6:	mov    BYTE PTR [rax],0x1
  4711f9:	mov    rax,QWORD PTR [rbp-0x88]
  471200:	mov    BYTE PTR [rax+0x1],0x21
  471204:	mov    rax,QWORD PTR [rbp-0x90]
  47120b:	movzx  edx,WORD PTR [rax+0x12]
  47120f:	mov    rax,QWORD PTR [rbp-0x88]
  471216:	mov    WORD PTR [rax+0x12],dx
  47121a:	mov    rax,QWORD PTR [rbp-0x88]
  471221:	add    rax,0x14
  471225:	mov    QWORD PTR [rbp-0x30],rax
  471229:	mov    rcx,QWORD PTR [rbp-0x78]
  47122d:	mov    rax,QWORD PTR [rbp-0x30]
  471231:	mov    edx,0x2a
  471236:	mov    rsi,rcx
  471239:	mov    rdi,rax
  47123c:	call   0x44bfc8
  471241:	mov    edx,DWORD PTR [rbp-0x28]
  471244:	mov    rax,QWORD PTR [rbp-0x30]
  471248:	mov    DWORD PTR [rax+0xa],edx
  47124b:	mov    eax,DWORD PTR [rbp-0xb0]
  471251:	mov    edx,eax
  471253:	mov    rax,QWORD PTR [rbp-0x30]
  471257:	mov    DWORD PTR [rax+0xe],edx
  47125a:	mov    edx,DWORD PTR [rbp-0x24]
  47125d:	mov    rax,QWORD PTR [rbp-0x30]
  471261:	mov    DWORD PTR [rax+0x12],edx
  471264:	mov    rax,QWORD PTR [rbp-0x88]
  47126b:	movzx  eax,WORD PTR [rax+0x12]
  47126f:	movzx  eax,ax
  471272:	lea    edx,[rax+0x14]
  471275:	mov    rax,QWORD PTR [rbp-0x4d8]
  47127c:	mov    rcx,QWORD PTR [rbp-0x88]
  471283:	mov    rsi,rcx
  471286:	mov    rdi,rax
  471289:	call   0x4956a8
  47128e:	add    rsp,0x4e8
  471295:	pop    rbx
  471296:	pop    r12
  471298:	pop    r13
  47129a:	leave
  47129b:	ret


# ARCHIVE ENTRY: gs-architecture-static-20261003/evidence/network-func-47f5b0.asm
; EH range 0x47f5b0..0x47fafe, symbol unnamed
  47f5b0:	push   rbp
  47f5b1:	mov    rbp,rsp
  47f5b4:	push   rbx
  47f5b5:	sub    rsp,0x148
  47f5bc:	mov    QWORD PTR [rbp-0x118],rdi
  47f5c3:	mov    QWORD PTR [rbp-0x120],rsi
  47f5ca:	mov    QWORD PTR [rbp-0x128],rdx
  47f5d1:	mov    QWORD PTR [rbp-0x58],0x0
  47f5d9:	mov    DWORD PTR [rbp-0x50],0x0
  47f5e0:	mov    DWORD PTR [rbp-0x4c],0x0
  47f5e7:	mov    DWORD PTR [rbp-0x48],0x0
  47f5ee:	mov    rax,QWORD PTR [rbp-0x128]
  47f5f5:	mov    DWORD PTR [rbp-0x50],eax
  47f5f8:	mov    rax,QWORD PTR [rbp-0x120]
  47f5ff:	mov    QWORD PTR [rbp-0x58],rax
  47f603:	cmp    QWORD PTR [rbp-0x58],0x0
  47f608:	setne  al
  47f60b:	test   al,al
  47f60d:	je     0x47faf3
  47f613:	mov    rax,QWORD PTR [rbp-0x58]
  47f617:	movzx  eax,BYTE PTR [rax]
  47f61a:	mov    BYTE PTR [rbp-0x41],al
  47f61d:	cmp    BYTE PTR [rbp-0x41],0xb
  47f621:	jne    0x47faf2
  47f627:	mov    rax,QWORD PTR [rbp-0x58]
  47f62b:	mov    QWORD PTR [rbp-0x40],rax
  47f62f:	mov    rax,QWORD PTR [rbp-0x40]
  47f633:	mov    eax,DWORD PTR [rax+0x69]
  47f636:	mov    DWORD PTR [rbp-0x34],eax
  47f639:	mov    eax,DWORD PTR [rbp-0x50]
  47f63c:	cdqe
  47f63e:	mov    edx,DWORD PTR [rbp-0x34]
  47f641:	movsxd rdx,edx
  47f644:	add    rdx,0x6d
  47f648:	cmp    rax,rdx
  47f64b:	je     0x47f691
  47f64d:	mov    rax,QWORD PTR [rbp-0x40]
  47f651:	mov    rax,QWORD PTR [rax+0x4d]
  47f655:	mov    DWORD PTR [rbp-0x34],eax
  47f658:	mov    eax,DWORD PTR [rbp-0x50]
  47f65b:	cdqe
  47f65d:	mov    edx,DWORD PTR [rbp-0x34]
  47f660:	movsxd rdx,edx
  47f663:	add    rdx,0x55
  47f667:	cmp    rax,rdx
  47f66a:	je     0x47f68a
  47f66c:	mov    edx,0x61
  47f671:	mov    esi,0x135a5c8
  47f676:	mov    edi,0x3
  47f67b:	mov    eax,0x0
  47f680:	call   0xf6029c
  47f685:	jmp    0x47faf3
  47f68a:	mov    DWORD PTR [rbp-0x4c],0x1
  47f691:	mov    eax,DWORD PTR [rbp-0x34]
  47f694:	cmp    eax,0x4a
  47f697:	ja     0x47f6b7
  47f699:	mov    edx,0x62
  47f69e:	mov    esi,0x135a5c8
  47f6a3:	mov    edi,0x3
  47f6a8:	mov    eax,0x0
  47f6ad:	call   0xf6029c
  47f6b2:	jmp    0x47faf3
  47f6b7:	mov    rax,QWORD PTR [rbp-0x40]
  47f6bb:	add    rax,0x6d
  47f6bf:	mov    QWORD PTR [rbp-0x30],rax
  47f6c3:	mov    rax,QWORD PTR [rbp-0x30]
  47f6c7:	mov    eax,DWORD PTR [rax]
  47f6c9:	cmp    eax,DWORD PTR [rbp-0x34]
  47f6cc:	je     0x47f70a
  47f6ce:	mov    rax,QWORD PTR [rbp-0x40]
  47f6d2:	add    rax,0x55
  47f6d6:	mov    QWORD PTR [rbp-0x30],rax
  47f6da:	mov    rax,QWORD PTR [rbp-0x30]
  47f6de:	mov    eax,DWORD PTR [rax]
  47f6e0:	cmp    eax,DWORD PTR [rbp-0x34]
  47f6e3:	je     0x47f703
  47f6e5:	mov    edx,0x63
  47f6ea:	mov    esi,0x135a5c8
  47f6ef:	mov    edi,0x3
  47f6f4:	mov    eax,0x0
  47f6f9:	call   0xf6029c
  47f6fe:	jmp    0x47faf3
  47f703:	mov    DWORD PTR [rbp-0x4c],0x1
  47f70a:	mov    rax,QWORD PTR [rbp-0x30]
  47f70e:	mov    eax,DWORD PTR [rax]
  47f710:	mov    edx,eax
  47f712:	mov    rax,QWORD PTR [rbp-0x30]
  47f716:	mov    eax,DWORD PTR [rax+0xa]
  47f719:	cdqe
  47f71b:	add    rax,0x1aa
  47f721:	cmp    rdx,rax
  47f724:	jae    0x47f744
  47f726:	mov    edx,0x64
  47f72b:	mov    esi,0x135a5c8
  47f730:	mov    edi,0x3
  47f735:	mov    eax,0x0
  47f73a:	call   0xf6029c
  47f73f:	jmp    0x47faf3
  47f744:	mov    rax,QWORD PTR [rbp-0x30]
  47f748:	mov    edx,DWORD PTR [rax]
  47f74a:	mov    eax,0x0
  47f74f:	add    rax,0x8
  47f753:	mov    ecx,edx
  47f755:	sub    ecx,eax
  47f757:	mov    eax,ecx
  47f759:	mov    rdx,QWORD PTR [rbp-0x30]
  47f75d:	lea    rcx,[rdx+0x8]
  47f761:	mov    edx,eax
  47f763:	mov    rsi,rcx
  47f766:	mov    edi,0x0
  47f76b:	call   0xf54127
  47f770:	mov    DWORD PTR [rbp-0x24],eax
  47f773:	mov    rdx,QWORD PTR [rbp-0x30]
  47f777:	mov    rax,QWORD PTR [rbp-0x30]
  47f77b:	mov    eax,DWORD PTR [rax+0xa]
  47f77e:	cdqe
  47f780:	lea    rax,[rdx+rax*1]
  47f784:	mov    QWORD PTR [rbp-0x20],rax
  47f788:	mov    rax,QWORD PTR [rbp-0x20]
  47f78c:	mov    BYTE PTR [rax+0x23],0x0
  47f790:	mov    rax,QWORD PTR [rbp-0x20]
  47f794:	mov    BYTE PTR [rax+0x65],0x0
  47f798:	mov    BYTE PTR [rbp-0x110],0x22
  47f79f:	mov    rax,QWORD PTR [rbp-0x40]
  47f7a3:	mov    eax,DWORD PTR [rax+0x1]
  47f7a6:	mov    DWORD PTR [rbp-0x10f],eax
  47f7ac:	mov    rax,QWORD PTR [rbp-0x40]
  47f7b0:	lea    rcx,[rax+0x5]
  47f7b4:	lea    rax,[rbp-0x110]
  47f7bb:	add    rax,0x5
  47f7bf:	mov    edx,0x10
  47f7c4:	mov    rsi,rcx
  47f7c7:	mov    rdi,rax
  47f7ca:	call   0x44bfc8
  47f7cf:	mov    rax,QWORD PTR [rbp-0x20]
  47f7d3:	lea    rdx,[rax+0x4]
  47f7d7:	lea    rax,[rbp-0x110]
  47f7de:	add    rax,0x35
  47f7e2:	mov    rsi,rdx
  47f7e5:	mov    rdi,rax
  47f7e8:	call   0x44b3e8
  47f7ed:	mov    rax,QWORD PTR [rbp-0x20]
  47f7f1:	lea    rdx,[rax+0x46]
  47f7f5:	lea    rax,[rbp-0x110]
  47f7fc:	add    rax,0x15
  47f800:	mov    rsi,rdx
  47f803:	mov    rdi,rax
  47f806:	call   0x44b3e8
  47f80b:	mov    BYTE PTR [rbp-0xbb],0x0
  47f812:	mov    rax,QWORD PTR [rbp-0x118]
  47f819:	mov    rax,QWORD PTR [rax+0x10]
  47f81d:	lea    rdx,[rbp-0x60]
  47f821:	mov    rsi,rdx
  47f824:	mov    rdi,rax
  47f827:	call   0x673eda
  47f82c:	mov    DWORD PTR [rbp-0x14],eax
  47f82f:	mov    edx,DWORD PTR [rip+0x1adc0d3]        # 0x1f5b908
  47f835:	mov    rax,QWORD PTR [rbp-0x20]
  47f839:	movzx  eax,BYTE PTR [rax+0x66]
  47f83d:	movzx  eax,al
  47f840:	mov    ecx,eax
  47f842:	and    ecx,0x3
  47f845:	mov    rax,QWORD PTR [rbp-0x118]
  47f84c:	mov    rax,QWORD PTR [rax+0x10]
  47f850:	mov    esi,ecx
  47f852:	mov    rdi,rax
  47f855:	call   0x67d6b6
  47f85a:	mov    DWORD PTR [rbp-0x48],eax
  47f85d:	mov    rax,QWORD PTR [rbp-0x30]
  47f861:	mov    eax,DWORD PTR [rax+0x4]
  47f864:	cmp    eax,DWORD PTR [rbp-0x24]
  47f867:	jne    0x47faa8
  47f86d:	cmp    DWORD PTR [rbp-0x48],0x0
  47f871:	je     0x47faa8
  47f877:	mov    edx,DWORD PTR [rbp-0x5c]
  47f87a:	mov    eax,DWORD PTR [rip+0x1adc088]        # 0x1f5b908
  47f880:	cmp    edx,eax
  47f882:	jge    0x47fa77
  47f888:	mov    rax,QWORD PTR [rbp-0x40]
  47f88c:	mov    rdx,QWORD PTR [rax+0x15]
  47f890:	mov    QWORD PTR [rbp-0xb0],rdx
  47f897:	mov    rax,QWORD PTR [rax+0x1d]
  47f89b:	mov    QWORD PTR [rbp-0xa8],rax
  47f8a2:	mov    rax,QWORD PTR [rbp-0x40]
  47f8a6:	mov    rdx,QWORD PTR [rax+0x25]
  47f8aa:	mov    QWORD PTR [rbp-0xa0],rdx
  47f8b1:	mov    rax,QWORD PTR [rax+0x2d]
  47f8b5:	mov    QWORD PTR [rbp-0x98],rax
  47f8bc:	mov    rax,QWORD PTR [rbp-0x40]
  47f8c0:	mov    rdx,QWORD PTR [rax+0x5]
  47f8c4:	mov    QWORD PTR [rbp-0x90],rdx
  47f8cb:	mov    rax,QWORD PTR [rax+0xd]
  47f8cf:	mov    QWORD PTR [rbp-0x88],rax
  47f8d6:	mov    rax,QWORD PTR [rbp-0x40]
  47f8da:	mov    eax,DWORD PTR [rax+0x35]
  47f8dd:	mov    DWORD PTR [rbp-0x80],eax
  47f8e0:	mov    rax,QWORD PTR [rbp-0x40]
  47f8e4:	mov    eax,DWORD PTR [rax+0x39]
  47f8e7:	mov    DWORD PTR [rbp-0x7c],eax
  47f8ea:	mov    rax,QWORD PTR [rbp-0x40]
  47f8ee:	mov    eax,DWORD PTR [rax+0x3d]
  47f8f1:	mov    DWORD PTR [rbp-0x78],eax
  47f8f4:	cmp    DWORD PTR [rbp-0x4c],0x0
  47f8f8:	jne    0x47f95e
  47f8fa:	mov    rax,QWORD PTR [rbp-0x40]
  47f8fe:	mov    eax,DWORD PTR [rax+0x51]
  47f901:	and    eax,0x2
  47f904:	test   eax,eax
  47f906:	je     0x47f95e
  47f908:	mov    rax,QWORD PTR [rip+0x1ae6001]        # 0x1f65910
  47f90f:	test   rax,rax
  47f912:	je     0x47f95e
  47f914:	mov    rax,QWORD PTR [rip+0x1ae5ff5]        # 0x1f65910
  47f91b:	mov    rax,QWORD PTR [rax]
  47f91e:	add    rax,0x8
  47f922:	mov    rax,QWORD PTR [rax]
  47f925:	mov    rdx,QWORD PTR [rbp-0x40]
  47f929:	add    rdx,0x55
  47f92d:	mov    rcx,QWORD PTR [rbp-0x20]
  47f931:	lea    rbx,[rcx+0x46]
  47f935:	mov    rcx,QWORD PTR [rip+0x1ae5fd4]        # 0x1f65910
  47f93c:	mov    rsi,rbx
  47f93f:	mov    rdi,rcx
  47f942:	call   rax
  47f944:	mov    rax,QWORD PTR [rbp-0x20]
  47f948:	add    rax,0x46
  47f94c:	mov    rdx,rax
  47f94f:	mov    esi,0xffffffff
  47f954:	mov    edi,0x1f65800
  47f959:	call   0x488796
  47f95e:	mov    rax,QWORD PTR [rbp-0x40]
  47f962:	mov    eax,DWORD PTR [rax+0x41]
  47f965:	test   eax,eax
  47f967:	je     0x47f975
  47f969:	mov    rax,QWORD PTR [rbp-0x40]
  47f96d:	mov    eax,DWORD PTR [rax+0x41]
  47f970:	cmp    eax,0x2
  47f973:	jne    0x47f97e
  47f975:	mov    DWORD PTR [rbp-0x74],0x0
  47f97c:	jmp    0x47f988
  47f97e:	mov    rax,QWORD PTR [rbp-0x40]
  47f982:	mov    eax,DWORD PTR [rax+0x41]
  47f985:	mov    DWORD PTR [rbp-0x74],eax
  47f988:	mov    DWORD PTR [rbp-0x74],0x1
  47f98f:	mov    rax,QWORD PTR [rbp-0x40]
  47f993:	mov    eax,DWORD PTR [rax+0x45]
  47f996:	mov    DWORD PTR [rbp-0x70],eax
  47f999:	mov    rax,QWORD PTR [rbp-0x40]
  47f99d:	mov    eax,DWORD PTR [rax+0x49]
  47f9a0:	mov    DWORD PTR [rbp-0x6c],eax
  47f9a3:	mov    rax,QWORD PTR [rbp-0x118]
  47f9aa:	mov    rax,QWORD PTR [rax+0x10]
  47f9ae:	mov    rdx,QWORD PTR [rbp-0x30]
  47f9b2:	lea    rbx,[rbp-0xb0]
  47f9b9:	mov    QWORD PTR [rsp+0x10],0x0
  47f9c2:	mov    DWORD PTR [rsp+0x8],0x0
  47f9ca:	mov    DWORD PTR [rsp],0x0
  47f9d1:	mov    r9d,0x0
  47f9d7:	mov    r8d,0x0
  47f9dd:	mov    rcx,rdx
  47f9e0:	mov    edx,0x0
  47f9e5:	mov    rsi,rbx
  47f9e8:	mov    rdi,rax
  47f9eb:	call   0x673f24
  47f9f0:	test   eax,eax
  47f9f2:	setg   al
  47f9f5:	test   al,al
  47f9f7:	je     0x47fa4b
  47f9f9:	mov    BYTE PTR [rbp-0xbb],0x1
  47fa00:	mov    ecx,DWORD PTR [rip+0x1adbf02]        # 0x1f5b908
  47fa06:	mov    eax,DWORD PTR [rbp-0x5c]
  47fa09:	lea    ebx,[rax+0x1]
  47fa0c:	mov    rax,QWORD PTR [rbp-0x20]
  47fa10:	lea    rdx,[rax+0x4]
  47fa14:	mov    rax,QWORD PTR [rbp-0x20]
  47fa18:	add    rax,0x46
  47fa1c:	mov    r9d,ecx
  47fa1f:	mov    r8d,ebx
  47fa22:	mov    rcx,rdx
  47fa25:	mov    rdx,rax
  47fa28:	mov    esi,0x135a608
  47fa2d:	mov    edi,0x6
  47fa32:	mov    eax,0x0
  47fa37:	call   0xf6029c
  47fa3c:	mov    edi,0x1f5b900
  47fa41:	call   0x4559c0
  47fa46:	jmp    0x47fad2
  47fa4b:	mov    rax,QWORD PTR [rbp-0x20]
  47fa4f:	lea    rdx,[rax+0x4]
  47fa53:	mov    rax,QWORD PTR [rbp-0x20]
  47fa57:	add    rax,0x46
  47fa5b:	mov    rcx,rdx
  47fa5e:	mov    rdx,rax
  47fa61:	mov    esi,0x135a650
  47fa66:	mov    edi,0x3
  47fa6b:	mov    eax,0x0
  47fa70:	call   0xf6029c
  47fa75:	jmp    0x47fad2
  47fa77:	mov    rax,QWORD PTR [rbp-0x20]
  47fa7b:	lea    rcx,[rax+0x4]
  47fa7f:	mov    rax,QWORD PTR [rbp-0x20]
  47fa83:	lea    rdx,[rax+0x46]
  47fa87:	mov    eax,DWORD PTR [rbp-0x5c]
  47fa8a:	mov    r8,rcx
  47fa8d:	mov    rcx,rdx
  47fa90:	mov    edx,eax
  47fa92:	mov    esi,0x135a698
  47fa97:	mov    edi,0x6
  47fa9c:	mov    eax,0x0
  47faa1:	call   0xf6029c
  47faa6:	jmp    0x47fad2
  47faa8:	mov    rax,QWORD PTR [rbp-0x20]
  47faac:	lea    rdx,[rax+0x4]
  47fab0:	mov    rax,QWORD PTR [rbp-0x20]
  47fab4:	add    rax,0x46
  47fab8:	mov    rcx,rdx
  47fabb:	mov    rdx,rax
  47fabe:	mov    esi,0x135a710
  47fac3:	mov    edi,0x3
  47fac8:	mov    eax,0x0
  47facd:	call   0xf6029c
  47fad2:	lea    rcx,[rbp-0x110]
  47fad9:	mov    rax,QWORD PTR [rbp-0x118]
  47fae0:	mov    edx,0x56
  47fae5:	mov    rsi,rcx
  47fae8:	mov    rdi,rax
  47faeb:	call   0x47f46e
  47faf0:	jmp    0x47faf3
  47faf2:	nop
  47faf3:	add    rsp,0x148
  47fafa:	pop    rbx
  47fafb:	leave
  47fafc:	ret
  47fafd:	nop


# ARCHIVE ENTRY: gs-architecture-static-20261003/evidence/network-func-48645e.asm
; EH range 0x48645e..0x486894, symbol unnamed
  48645e:	push   rbp
  48645f:	mov    rbp,rsp
  486462:	push   rbx
  486463:	sub    rsp,0x68
  486467:	mov    QWORD PTR [rbp-0x68],rdi
  48646b:	mov    DWORD PTR [rbp-0x48],0x0
  486472:	mov    rax,QWORD PTR [rbp-0x68]
  486476:	mov    rdx,QWORD PTR [rax+0xf8]
  48647d:	mov    rax,QWORD PTR [rbp-0x68]
  486481:	mov    eax,DWORD PTR [rax+0x100]
  486487:	mov    rcx,QWORD PTR [rbp-0x68]
  48648b:	lea    rbx,[rcx+0xb0]
  486492:	lea    rcx,[rbp-0x48]
  486496:	mov    esi,eax
  486498:	mov    rdi,rbx
  48649b:	call   0x4abb42
  4864a0:	mov    DWORD PTR [rbp-0x44],eax
  4864a3:	cmp    DWORD PTR [rbp-0x44],0x0
  4864a7:	je     0x48687c
  4864ad:	mov    eax,DWORD PTR [rbp-0x48]
  4864b0:	test   eax,eax
  4864b2:	je     0x48687f
  4864b8:	mov    rax,QWORD PTR [rbp-0x68]
  4864bc:	mov    rax,QWORD PTR [rax+0xf8]
  4864c3:	mov    QWORD PTR [rbp-0x40],rax
  4864c7:	mov    rax,QWORD PTR [rbp-0x68]
  4864cb:	mov    rax,QWORD PTR [rax+0xf8]
  4864d2:	mov    edx,DWORD PTR [rbp-0x48]
  4864d5:	movsxd rdx,edx
  4864d8:	shl    rdx,0x4
  4864dc:	add    rax,rdx
  4864df:	mov    QWORD PTR [rbp-0x38],rax
  4864e3:	jmp    0x486864
  4864e8:	mov    rax,QWORD PTR [rbp-0x40]
  4864ec:	mov    eax,DWORD PTR [rax]
  4864ee:	and    eax,0x800000
  4864f3:	test   eax,eax
  4864f5:	je     0x48651d
  4864f7:	mov    rax,QWORD PTR [rbp-0x40]
  4864fb:	mov    rcx,QWORD PTR [rax+0x8]
  4864ff:	mov    rax,QWORD PTR [rbp-0x68]
  486503:	lea    rdx,[rbp-0x4c]
  486507:	mov    rsi,rcx
  48650a:	mov    rdi,rax
  48650d:	call   0x49c282
  486512:	xor    eax,0x1
  486515:	test   al,al
  486517:	jne    0x48685b
  48651d:	mov    rax,QWORD PTR [rbp-0x40]
  486521:	mov    eax,DWORD PTR [rax]
  486523:	and    eax,0x1
  486526:	test   eax,eax
  486528:	je     0x48685e
  48652e:	mov    QWORD PTR [rbp-0x58],0x0
  486536:	jmp    0x486539
  486538:	nop
  486539:	mov    rax,QWORD PTR [rbp-0x58]
  48653d:	test   rax,rax
  486540:	je     0x486561
  486542:	mov    rax,QWORD PTR [rbp-0x58]
  486546:	mov    rax,QWORD PTR [rax]
  486549:	add    rax,0x10
  48654d:	mov    rax,QWORD PTR [rax]
  486550:	mov    rdx,QWORD PTR [rbp-0x58]
  486554:	mov    rdi,rdx
  486557:	call   rax
  486559:	mov    QWORD PTR [rbp-0x58],0x0
  486561:	cmp    QWORD PTR [rbp-0x40],0x0
  486566:	je     0x486824
  48656c:	mov    rax,QWORD PTR [rbp-0x40]
  486570:	mov    rax,QWORD PTR [rax+0x8]
  486574:	test   rax,rax
  486577:	je     0x486827
  48657d:	mov    rax,QWORD PTR [rbp-0x40]
  486581:	mov    rax,QWORD PTR [rax+0x8]
  486585:	mov    rax,QWORD PTR [rax]
  486588:	add    rax,0x58
  48658c:	mov    rax,QWORD PTR [rax]
  48658f:	mov    rdx,QWORD PTR [rbp-0x40]
  486593:	mov    rdx,QWORD PTR [rdx+0x8]
  486597:	mov    rdi,rdx
  48659a:	call   rax
  48659c:	mov    DWORD PTR [rbp-0x4c],eax
  48659f:	mov    eax,DWORD PTR [rbp-0x4c]
  4865a2:	cmp    eax,0xf423f
  4865a7:	jne    0x4865ea
  4865a9:	mov    rax,QWORD PTR [rbp-0x40]
  4865ad:	mov    rax,QWORD PTR [rax+0x8]
  4865b1:	test   rax,rax
  4865b4:	je     0x48682a
  4865ba:	mov    rax,QWORD PTR [rbp-0x40]
  4865be:	mov    rax,QWORD PTR [rax+0x8]
  4865c2:	mov    rax,QWORD PTR [rax]
  4865c5:	add    rax,0x10
  4865c9:	mov    rax,QWORD PTR [rax]
  4865cc:	mov    rdx,QWORD PTR [rbp-0x40]
  4865d0:	mov    rdx,QWORD PTR [rdx+0x8]
  4865d4:	mov    rdi,rdx
  4865d7:	call   rax
  4865d9:	mov    rax,QWORD PTR [rbp-0x40]
  4865dd:	mov    QWORD PTR [rax+0x8],0x0
  4865e5:	jmp    0x486831
  4865ea:	mov    edx,DWORD PTR [rbp-0x4c]
  4865ed:	mov    rax,QWORD PTR [rbp-0x68]
  4865f1:	mov    esi,edx
  4865f3:	mov    rdi,rax
  4865f6:	call   0x48e932
  4865fb:	test   eax,eax
  4865fd:	sete   al
  486600:	test   al,al
  486602:	je     0x486622
  486604:	mov    eax,DWORD PTR [rbp-0x4c]
  486607:	mov    edx,eax
  486609:	mov    esi,0x135adfb
  48660e:	mov    edi,0x3
  486613:	mov    eax,0x0
  486618:	call   0xf6029c
  48661d:	jmp    0x486831
  486622:	mov    rax,QWORD PTR [rbp-0x40]
  486626:	mov    rax,QWORD PTR [rax+0x8]
  48662a:	mov    rax,QWORD PTR [rax]
  48662d:	add    rax,0x38
  486631:	mov    rax,QWORD PTR [rax]
  486634:	mov    rdx,QWORD PTR [rbp-0x40]
  486638:	mov    rdx,QWORD PTR [rdx+0x8]
  48663c:	lea    rcx,[rbp-0x58]
  486640:	mov    rsi,rcx
  486643:	mov    rdi,rdx
  486646:	call   rax
  486648:	mov    DWORD PTR [rbp-0x44],eax
  48664b:	cmp    DWORD PTR [rbp-0x44],0xfffffffe
  48664f:	je     0x48682d
  486655:	cmp    DWORD PTR [rbp-0x44],0xffffffff
  486659:	jne    0x48668c
  48665b:	mov    eax,DWORD PTR [rbp-0x4c]
  48665e:	mov    edx,eax
  486660:	mov    esi,0x135ae18
  486665:	mov    edi,0x3
  48666a:	mov    eax,0x0
  48666f:	call   0xf6029c
  486674:	mov    eax,DWORD PTR [rbp-0x4c]
  486677:	mov    edx,eax
  486679:	mov    rax,QWORD PTR [rbp-0x68]
  48667d:	mov    esi,edx
  48667f:	mov    rdi,rax
  486682:	call   0x4863e4
  486687:	jmp    0x486831
  48668c:	cmp    DWORD PTR [rbp-0x44],0xfffffffd
  486690:	jne    0x486750
  486696:	mov    eax,DWORD PTR [rbp-0x4c]
  486699:	mov    edx,eax
  48669b:	mov    rax,QWORD PTR [rbp-0x68]
  48669f:	mov    esi,edx
  4866a1:	mov    rdi,rax
  4866a4:	call   0x48637e
  4866a9:	mov    rdx,rax
  4866ac:	mov    eax,DWORD PTR [rbp-0x4c]
  4866af:	mov    rcx,rdx
  4866b2:	mov    edx,eax
  4866b4:	mov    esi,0x135ae48
  4866b9:	mov    edi,0x1000004
  4866be:	mov    eax,0x0
  4866c3:	call   0xf6029c
  4866c8:	mov    edx,DWORD PTR [rbp-0x4c]
  4866cb:	mov    rax,QWORD PTR [rbp-0x68]
  4866cf:	mov    esi,edx
  4866d1:	mov    rdi,rax
  4866d4:	call   0x45b788
  4866d9:	mov    DWORD PTR [rbp-0x1c],eax
  4866dc:	mov    QWORD PTR [rbp-0x18],0x135aea1
  4866e4:	mov    rcx,QWORD PTR [rbp-0x18]
  4866e8:	mov    eax,DWORD PTR [rbp-0x1c]
  4866eb:	movsxd rdx,eax
  4866ee:	mov    rax,QWORD PTR [rip+0x1ad528b]        # 0x1f5b980
  4866f5:	mov    esi,0x40
  4866fa:	mov    rdi,rax
  4866fd:	call   0x676a16
  486702:	mov    BYTE PTR [rbp-0x60],0x32
  486706:	mov    BYTE PTR [rbp-0x5f],0x20
  48670a:	mov    DWORD PTR [rbp-0x5e],0x0
  486711:	mov    eax,DWORD PTR [rbp-0x4c]
  486714:	lea    rcx,[rbp-0x60]
  486718:	mov    edx,0x6
  48671d:	mov    rsi,rcx
  486720:	mov    edi,eax
  486722:	call   0x485df4
  486727:	mov    edx,DWORD PTR [rbp-0x4c]
  48672a:	mov    rax,QWORD PTR [rbp-0x68]
  48672e:	mov    esi,edx
  486730:	mov    rdi,rax
  486733:	call   0x48643c
  486738:	mov    eax,DWORD PTR [rbp-0x4c]
  48673b:	mov    edx,eax
  48673d:	mov    rax,QWORD PTR [rbp-0x68]
  486741:	mov    esi,edx
  486743:	mov    rdi,rax
  486746:	call   0x4863e4
  48674b:	jmp    0x486831
  486750:	mov    rax,QWORD PTR [rbp-0x58]
  486754:	mov    rax,QWORD PTR [rax]
  486757:	add    rax,0x18
  48675b:	mov    rax,QWORD PTR [rax]
  48675e:	mov    rdx,QWORD PTR [rbp-0x58]
  486762:	mov    rdi,rdx
  486765:	call   rax
  486767:	mov    QWORD PTR [rbp-0x30],rax
  48676b:	mov    rax,QWORD PTR [rbp-0x58]
  48676f:	mov    rax,QWORD PTR [rax]
  486772:	add    rax,0x20
  486776:	mov    rax,QWORD PTR [rax]
  486779:	mov    rdx,QWORD PTR [rbp-0x58]
  48677d:	mov    rdi,rdx
  486780:	call   rax
  486782:	mov    DWORD PTR [rbp-0x28],eax
  486785:	mov    rax,QWORD PTR [rbp-0x30]
  486789:	movzx  eax,BYTE PTR [rax]
  48678c:	movzx  eax,al
  48678f:	mov    DWORD PTR [rbp-0x24],eax
  486792:	cmp    DWORD PTR [rbp-0x24],0x0
  486796:	js     0x4867a1
  486798:	cmp    DWORD PTR [rbp-0x24],0xff
  48679f:	jle    0x4867bc
  4867a1:	mov    eax,DWORD PTR [rbp-0x24]
  4867a4:	mov    edx,eax
  4867a6:	mov    esi,0x135aeb8
  4867ab:	mov    edi,0x3
  4867b0:	mov    eax,0x0
  4867b5:	call   0xf6029c
  4867ba:	jmp    0x486831
  4867bc:	mov    edx,DWORD PTR [rbp-0x24]
  4867bf:	mov    eax,DWORD PTR [rbp-0x24]
  4867c2:	cdqe
  4867c4:	add    rax,0x100
  4867ca:	mov    eax,DWORD PTR [rax*4+0x1f5ba20]
  4867d1:	add    eax,DWORD PTR [rbp-0x28]
  4867d4:	movsxd rdx,edx
  4867d7:	add    rdx,0x100
  4867de:	mov    DWORD PTR [rdx*4+0x1f5ba20],eax
  4867e5:	mov    edx,DWORD PTR [rbp-0x4c]
  4867e8:	mov    rax,QWORD PTR [rbp-0x68]
  4867ec:	mov    esi,edx
  4867ee:	mov    rdi,rax
  4867f1:	call   0x49bab6
  4867f6:	mov    DWORD PTR [rbp-0x20],eax
  4867f9:	mov    ecx,DWORD PTR [rbp-0x28]
  4867fc:	mov    ebx,DWORD PTR [rbp-0x4c]
  4867ff:	mov    rdx,QWORD PTR [rbp-0x30]
  486803:	mov    rax,QWORD PTR [rbp-0x68]
  486807:	mov    esi,ebx
  486809:	mov    rdi,rax
  48680c:	call   0x486894
  486811:	xor    eax,0x1
  486814:	test   al,al
  486816:	jne    0x486830
  486818:	cmp    DWORD PTR [rbp-0x20],0x1e
  48681c:	jle    0x486538
  486822:	jmp    0x486831
  486824:	nop
  486825:	jmp    0x486831
  486827:	nop
  486828:	jmp    0x486831
  48682a:	nop
  48682b:	jmp    0x486831
  48682d:	nop
  48682e:	jmp    0x486831
  486830:	nop
  486831:	mov    rax,QWORD PTR [rbp-0x58]
  486835:	test   rax,rax
  486838:	je     0x48685f
  48683a:	mov    rax,QWORD PTR [rbp-0x58]
  48683e:	mov    rax,QWORD PTR [rax]
  486841:	add    rax,0x10
  486845:	mov    rax,QWORD PTR [rax]
  486848:	mov    rdx,QWORD PTR [rbp-0x58]
  48684c:	mov    rdi,rdx
  48684f:	call   rax
  486851:	mov    QWORD PTR [rbp-0x58],0x0
  486859:	jmp    0x48685f
  48685b:	nop
  48685c:	jmp    0x48685f
  48685e:	nop
  48685f:	add    QWORD PTR [rbp-0x40],0x10
  486864:	mov    rax,QWORD PTR [rbp-0x40]
  486868:	cmp    rax,QWORD PTR [rbp-0x38]
  48686c:	setb   al
  48686f:	test   al,al
  486871:	jne    0x4864e8
  486877:	jmp    0x48646b
  48687c:	nop
  48687d:	jmp    0x486880
  48687f:	nop
  486880:	mov    rax,QWORD PTR [rbp-0x68]
  486884:	mov    rdi,rax
  486887:	call   0x49b746
  48688c:	add    rsp,0x68
  486890:	pop    rbx
  486891:	leave
  486892:	ret
  486893:	nop


# ARCHIVE ENTRY: gs-architecture-static-20261003/evidence/network-func-486894.asm
; EH range 0x486894..0x4874d6, symbol unnamed
  486894:	push   rbp
  486895:	mov    rbp,rsp
  486898:	push   r12
  48689a:	push   rbx
  48689b:	sub    rsp,0x160
  4868a2:	mov    QWORD PTR [rbp-0x148],rdi
  4868a9:	mov    DWORD PTR [rbp-0x14c],esi
  4868af:	mov    QWORD PTR [rbp-0x158],rdx
  4868b6:	mov    QWORD PTR [rbp-0x160],rcx
  4868bd:	mov    rax,QWORD PTR [rbp-0x148]
  4868c4:	mov    edx,DWORD PTR [rbp-0x14c]
  4868ca:	mov    esi,edx
  4868cc:	mov    rdi,rax
  4868cf:	call   0x49bb9c
  4868d4:	mov    DWORD PTR [rbp-0x48],eax
  4868d7:	mov    rax,QWORD PTR [rbp-0x148]
  4868de:	mov    edx,DWORD PTR [rbp-0x14c]
  4868e4:	mov    esi,edx
  4868e6:	mov    rdi,rax
  4868e9:	call   0x45b788
  4868ee:	mov    DWORD PTR [rbp-0x44],eax
  4868f1:	mov    eax,DWORD PTR [rbp-0x14c]
  4868f7:	movsxd rbx,eax
  4868fa:	mov    rsi,QWORD PTR [rbp-0x160]
  486901:	mov    rcx,QWORD PTR [rbp-0x158]
  486908:	mov    edx,DWORD PTR [rbp-0x44]
  48690b:	mov    rax,QWORD PTR [rbp-0x148]
  486912:	mov    r8,rsi
  486915:	mov    rsi,rbx
  486918:	mov    rdi,rax
  48691b:	call   0x4874d6
  486920:	test   eax,eax
  486922:	setne  al
  486925:	test   al,al
  486927:	je     0x486933
  486929:	mov    eax,0x1
  48692e:	jmp    0x4874c9
  486933:	mov    rax,QWORD PTR [rbp-0x160]
  48693a:	mov    edx,eax
  48693c:	mov    rax,QWORD PTR [rip+0x1ad503d]        # 0x1f5b980
  486943:	mov    rcx,QWORD PTR [rbp-0x158]
  48694a:	mov    rsi,rcx
  48694d:	mov    rdi,rax
  486950:	call   0x67b834
  486955:	test   eax,eax
  486957:	sete   al
  48695a:	test   al,al
  48695c:	je     0x486a82
  486962:	mov    edx,DWORD PTR [rbp-0x14c]
  486968:	mov    rax,QWORD PTR [rbp-0x148]
  48696f:	mov    esi,edx
  486971:	mov    rdi,rax
  486974:	call   0x48637e
  486979:	mov    rcx,rax
  48697c:	mov    rax,QWORD PTR [rip+0x1ad4ffd]        # 0x1f5b980
  486983:	mov    edx,DWORD PTR [rbp-0x14c]
  486989:	mov    r8,rcx
  48698c:	mov    ecx,edx
  48698e:	mov    edx,0x135aee0
  486993:	mov    esi,0x1
  486998:	mov    rdi,rax
  48699b:	mov    eax,0x0
  4869a0:	call   0x67d8dc
  4869a5:	mov    rax,QWORD PTR [rbp-0x148]
  4869ac:	mov    ecx,DWORD PTR [rbp-0x14c]
  4869b2:	mov    edx,0x1
  4869b7:	mov    esi,ecx
  4869b9:	mov    rdi,rax
  4869bc:	call   0x49bce0
  4869c1:	mov    QWORD PTR [rbp-0x90],0x0
  4869cc:	mov    QWORD PTR [rbp-0x88],0x0
  4869d7:	mov    QWORD PTR [rbp-0x80],0x0
  4869df:	mov    QWORD PTR [rbp-0x78],0x0
  4869e7:	cmp    DWORD PTR [rbp-0x44],0x0
  4869eb:	jle    0x486a0e
  4869ed:	mov    eax,DWORD PTR [rbp-0x44]
  4869f0:	movsxd rcx,eax
  4869f3:	lea    rdx,[rbp-0x90]
  4869fa:	mov    rax,QWORD PTR [rip+0x1ad4f7f]        # 0x1f5b980
  486a01:	mov    esi,0x0
  486a06:	mov    rdi,rax
  486a09:	call   0x675556
  486a0e:	mov    rax,QWORD PTR [rbp-0x158]
  486a15:	movzx  eax,BYTE PTR [rax]
  486a18:	movsx  ebx,al
  486a1b:	mov    edx,DWORD PTR [rbp-0x14c]
  486a21:	mov    rax,QWORD PTR [rbp-0x148]
  486a28:	mov    esi,edx
  486a2a:	mov    rdi,rax
  486a2d:	call   0x48637e
  486a32:	mov    rcx,rax
  486a35:	mov    edx,DWORD PTR [rbp-0x14c]
  486a3b:	lea    rax,[rbp-0x90]
  486a42:	mov    r9d,ebx
  486a45:	mov    r8,rcx
  486a48:	mov    ecx,edx
  486a4a:	mov    rdx,rax
  486a4d:	mov    esi,0x135af20
  486a52:	mov    edi,0x6
  486a57:	mov    eax,0x0
  486a5c:	call   0xf6029c
  486a61:	mov    edx,DWORD PTR [rbp-0x14c]
  486a67:	mov    rax,QWORD PTR [rbp-0x148]
  486a6e:	mov    esi,edx
  486a70:	mov    rdi,rax
  486a73:	call   0x4863e4
  486a78:	mov    eax,0x0
  486a7d:	jmp    0x4874c9
  486a82:	mov    eax,DWORD PTR [rbp-0x48]
  486a85:	cmp    eax,0x4
  486a88:	ja     0x4874c4
  486a8e:	mov    eax,eax
  486a90:	mov    rax,QWORD PTR [rax*8+0x135b098]
  486a98:	jmp    rax
  486a9a:	cmp    DWORD PTR [rbp-0x44],0x0
  486a9e:	je     0x4874ab
  486aa4:	mov    rax,QWORD PTR [rbp-0x158]
  486aab:	movzx  eax,BYTE PTR [rax]
  486aae:	cmp    al,0x20
  486ab0:	jne    0x486ae8
  486ab2:	mov    rcx,QWORD PTR [rbp-0x160]
  486ab9:	mov    rdx,QWORD PTR [rbp-0x158]
  486ac0:	mov    ebx,DWORD PTR [rbp-0x14c]
  486ac6:	mov    rax,QWORD PTR [rbp-0x148]
  486acd:	mov    esi,ebx
  486acf:	mov    rdi,rax
  486ad2:	call   0x487eb6
  486ad7:	xor    eax,0x1
  486ada:	test   al,al
  486adc:	je     0x486ae8
  486ade:	mov    eax,0x0
  486ae3:	jmp    0x4874c9
  486ae8:	mov    rax,QWORD PTR [rbp-0x158]
  486aef:	movzx  eax,BYTE PTR [rax]
  486af2:	cmp    al,0x73
  486af4:	jne    0x486b1d
  486af6:	mov    ebx,DWORD PTR [rbp-0x44]
  486af9:	mov    rcx,QWORD PTR [rbp-0x160]
  486b00:	mov    rdx,QWORD PTR [rbp-0x158]
  486b07:	mov    rax,QWORD PTR [rbp-0x148]
  486b0e:	mov    esi,ebx
  486b10:	mov    rdi,rax
  486b13:	call   0x488068
  486b18:	jmp    0x4874c4
  486b1d:	mov    rax,QWORD PTR [rbp-0x158]
  486b24:	movzx  eax,BYTE PTR [rax]
  486b27:	cmp    al,0x26
  486b29:	jne    0x486b5b
  486b2b:	mov    rax,QWORD PTR [rbp-0x158]
  486b32:	mov    QWORD PTR [rbp-0x40],rax
  486b36:	mov    rax,QWORD PTR [rbp-0x40]
  486b3a:	movzx  eax,BYTE PTR [rax+0x1]
  486b3e:	test   al,al
  486b40:	je     0x486b72
  486b42:	mov    rax,QWORD PTR [rbp-0x148]
  486b49:	mov    edx,DWORD PTR [rbp-0x14c]
  486b4f:	mov    esi,edx
  486b51:	mov    rdi,rax
  486b54:	call   0x49bd14
  486b59:	jmp    0x486b72
  486b5b:	mov    rax,QWORD PTR [rbp-0x148]
  486b62:	mov    edx,DWORD PTR [rbp-0x14c]
  486b68:	mov    esi,edx
  486b6a:	mov    rdi,rax
  486b6d:	call   0x49bd14
  486b72:	mov    rax,QWORD PTR [rbp-0x160]
  486b79:	mov    ecx,eax
  486b7b:	mov    rax,QWORD PTR [rip+0x1ad4dfe]        # 0x1f5b980
  486b82:	mov    rdx,QWORD PTR [rbp-0x158]
  486b89:	mov    ebx,DWORD PTR [rbp-0x44]
  486b8c:	mov    r8d,0x0
  486b92:	mov    esi,ebx
  486b94:	mov    rdi,rax
  486b97:	call   0x674fc0
  486b9c:	jmp    0x4874c4
  486ba1:	mov    ebx,DWORD PTR [rbp-0x14c]
  486ba7:	mov    rcx,QWORD PTR [rbp-0x160]
  486bae:	mov    rdx,QWORD PTR [rbp-0x158]
  486bb5:	mov    rax,QWORD PTR [rbp-0x148]
  486bbc:	mov    esi,ebx
  486bbe:	mov    rdi,rax
  486bc1:	call   0x488522
  486bc6:	test   eax,eax
  486bc8:	setne  al
  486bcb:	test   al,al
  486bcd:	je     0x4874ae
  486bd3:	mov    edx,DWORD PTR [rbp-0x14c]
  486bd9:	mov    rax,QWORD PTR [rbp-0x148]
  486be0:	mov    esi,edx
  486be2:	mov    rdi,rax
  486be5:	call   0x488bee
  486bea:	test   eax,eax
  486bec:	setne  al
  486bef:	test   al,al
  486bf1:	je     0x4874b1
  486bf7:	mov    rax,QWORD PTR [rbp-0x148]
  486bfe:	mov    ecx,DWORD PTR [rbp-0x14c]
  486c04:	mov    edx,0x2
  486c09:	mov    esi,ecx
  486c0b:	mov    rdi,rax
  486c0e:	call   0x49bc2c
  486c13:	jmp    0x4874c4
  486c18:	mov    ebx,DWORD PTR [rbp-0x14c]
  486c1e:	mov    rcx,QWORD PTR [rbp-0x160]
  486c25:	mov    rdx,QWORD PTR [rbp-0x158]
  486c2c:	mov    rax,QWORD PTR [rbp-0x148]
  486c33:	mov    esi,ebx
  486c35:	mov    rdi,rax
  486c38:	call   0x4880b4
  486c3d:	test   eax,eax
  486c3f:	setne  al
  486c42:	test   al,al
  486c44:	je     0x4874b4
  486c4a:	mov    edi,0x1f5b900
  486c4f:	call   0x4772f6
  486c54:	mov    edx,eax
  486c56:	mov    rax,QWORD PTR [rip+0x1ad4d23]        # 0x1f5b980
  486c5d:	mov    ecx,DWORD PTR [rbp-0x44]
  486c60:	mov    esi,ecx
  486c62:	mov    rdi,rax
  486c65:	call   0x67dc66
  486c6a:	mov    rax,QWORD PTR [rbp-0x148]
  486c71:	mov    ecx,DWORD PTR [rbp-0x14c]
  486c77:	mov    edx,0x3
  486c7c:	mov    esi,ecx
  486c7e:	mov    rdi,rax
  486c81:	call   0x49bc2c
  486c86:	mov    rax,QWORD PTR [rbp-0x148]
  486c8d:	mov    edx,DWORD PTR [rbp-0x14c]
  486c93:	mov    esi,edx
  486c95:	mov    rdi,rax
  486c98:	call   0x49bd7a
  486c9d:	mov    eax,DWORD PTR [rbp-0x44]
  486ca0:	movsxd rdx,eax
  486ca3:	mov    rax,QWORD PTR [rip+0x1ad4cd6]        # 0x1f5b980
  486caa:	mov    ecx,0x0
  486caf:	mov    esi,0x8
  486cb4:	mov    rdi,rax
  486cb7:	call   0x675556
  486cbc:	test   eax,eax
  486cbe:	setne  al
  486cc1:	mov    BYTE PTR [rbp-0x31],al
  486cc4:	mov    rax,QWORD PTR [rip+0x1ad4cb5]        # 0x1f5b980
  486ccb:	mov    edx,DWORD PTR [rbp-0x44]
  486cce:	mov    esi,edx
  486cd0:	mov    rdi,rax
  486cd3:	call   0x6745d6
  486cd8:	mov    BYTE PTR [rbp-0x140],0x0
  486cdf:	mov    BYTE PTR [rbp-0x13f],0x22
  486ce6:	mov    eax,DWORD PTR [rbp-0x44]
  486ce9:	movsxd rdx,eax
  486cec:	lea    rax,[rbp-0x140]
  486cf3:	lea    rbx,[rax+0x2]
  486cf7:	mov    rax,QWORD PTR [rip+0x1ad4c82]        # 0x1f5b980
  486cfe:	mov    rcx,rdx
  486d01:	mov    rdx,rbx
  486d04:	mov    esi,0x2
  486d09:	mov    rdi,rax
  486d0c:	call   0x675556
  486d11:	mov    eax,DWORD PTR [rbp-0x44]
  486d14:	movsxd rdx,eax
  486d17:	lea    rax,[rbp-0x140]
  486d1e:	lea    rbx,[rax+0x22]
  486d22:	mov    rax,QWORD PTR [rip+0x1ad4c57]        # 0x1f5b980
  486d29:	mov    rcx,rdx
  486d2c:	mov    rdx,rbx
  486d2f:	mov    esi,0x0
  486d34:	mov    rdi,rax
  486d37:	call   0x675556
  486d3c:	mov    rcx,QWORD PTR [rip+0x1ad4c3d]        # 0x1f5b980
  486d43:	lea    rax,[rbp-0x50]
  486d47:	mov    edx,DWORD PTR [rbp-0x44]
  486d4a:	mov    rsi,rcx
  486d4d:	mov    rdi,rax
  486d50:	call   0x67d9b2
  486d55:	lea    rax,[rbp-0x50]
  486d59:	mov    rdi,rax
  486d5c:	call   0x44c0f8
  486d61:	lea    rdx,[rbp-0x140]
  486d68:	lea    rcx,[rdx+0x42]
  486d6c:	mov    edx,0x10
  486d71:	mov    rsi,rax
  486d74:	mov    rdi,rcx
  486d77:	call   0x44b008
  486d7c:	lea    rax,[rbp-0x50]
  486d80:	mov    rdi,rax
  486d83:	call   0x44c1a8
  486d88:	mov    edx,DWORD PTR [rbp-0x14c]
  486d8e:	mov    rax,QWORD PTR [rbp-0x148]
  486d95:	mov    esi,edx
  486d97:	mov    rdi,rax
  486d9a:	call   0x48637e
  486d9f:	mov    QWORD PTR [rbp-0x30],rax
  486da3:	cmp    QWORD PTR [rbp-0x30],0x0
  486da8:	jne    0x486dcb
  486daa:	jmp    0x486dec
  486dac:	mov    ebx,edx
  486dae:	mov    r12,rax
  486db1:	lea    rax,[rbp-0x50]
  486db5:	mov    rdi,rax
  486db8:	call   0x44c1a8
  486dbd:	mov    rax,r12
  486dc0:	movsxd rdx,ebx
  486dc3:	mov    rdi,rax
  486dc6:	call   0x44b828
  486dcb:	mov    rax,QWORD PTR [rbp-0x30]
  486dcf:	lea    rdx,[rbp-0x140]
  486dd6:	lea    rcx,[rdx+0x6a]
  486dda:	mov    edx,0x10
  486ddf:	mov    rsi,rax
  486de2:	mov    rdi,rcx
  486de5:	call   0x44b008
  486dea:	jmp    0x486df3
  486dec:	mov    BYTE PTR [rbp-0xd6],0x0
  486df3:	mov    eax,DWORD PTR [rbp-0x14c]
  486df9:	mov    DWORD PTR [rbp-0xe6],eax
  486dff:	mov    eax,DWORD PTR [rbp-0x44]
  486e02:	movsxd rdx,eax
  486e05:	mov    rax,QWORD PTR [rip+0x1ad4b74]        # 0x1f5b980
  486e0c:	mov    ecx,0x0
  486e11:	mov    esi,0x8
  486e16:	mov    rdi,rax
  486e19:	call   0x675556
  486e1e:	test   eax,eax
  486e20:	setne  al
  486e23:	movzx  eax,al
  486e26:	mov    DWORD PTR [rbp-0xea],eax
  486e2c:	mov    eax,DWORD PTR [rbp-0x44]
  486e2f:	movsxd rdx,eax
  486e32:	mov    rax,QWORD PTR [rip+0x1ad4b47]        # 0x1f5b980
  486e39:	mov    ecx,0x0
  486e3e:	mov    esi,0x3
  486e43:	mov    rdi,rax
  486e46:	call   0x675556
  486e4b:	mov    DWORD PTR [rbp-0xee],eax
  486e51:	mov    eax,DWORD PTR [rbp-0x44]
  486e54:	movsxd rdx,eax
  486e57:	mov    rax,QWORD PTR [rip+0x1ad4b22]        # 0x1f5b980
  486e5e:	mov    rcx,rdx
  486e61:	mov    edx,0x0
  486e66:	mov    esi,0x20
  486e6b:	mov    rdi,rax
  486e6e:	call   0x675556
  486e73:	mov    BYTE PTR [rbp-0xe2],al
  486e79:	mov    eax,DWORD PTR [rbp-0x44]
  486e7c:	movsxd rdx,eax
  486e7f:	mov    rax,QWORD PTR [rip+0x1ad4afa]        # 0x1f5b980
  486e86:	mov    rcx,rdx
  486e89:	mov    edx,0x0
  486e8e:	mov    esi,0x45
  486e93:	mov    rdi,rax
  486e96:	call   0x675556
  486e9b:	mov    BYTE PTR [rbp-0xe1],al
  486ea1:	mov    eax,DWORD PTR [rbp-0x44]
  486ea4:	movsxd rdx,eax
  486ea7:	mov    rax,QWORD PTR [rip+0x1ad4ad2]        # 0x1f5b980
  486eae:	mov    ecx,0x0
  486eb3:	mov    esi,0x9
  486eb8:	mov    rdi,rax
  486ebb:	call   0x675556
  486ec0:	mov    WORD PTR [rbp-0xe0],ax
  486ec7:	mov    DWORD PTR [rbp-0xda],0xbc2
  486ed1:	lea    rax,[rbp-0x140]
  486ed8:	mov    edx,0x7a
  486edd:	mov    rsi,rax
  486ee0:	mov    edi,0x1f5de20
  486ee5:	call   0x4956a8
  486eea:	lea    rax,[rbp-0x140]
  486ef1:	lea    rdx,[rax+0x22]
  486ef5:	mov    rax,QWORD PTR [rip+0x1ad4a84]        # 0x1f5b980
  486efc:	mov    ecx,0x0
  486f01:	mov    esi,0x37
  486f06:	mov    rdi,rax
  486f09:	call   0x676a16
  486f0e:	mov    BYTE PTR [rbp-0x51],0x78
  486f12:	lea    rcx,[rbp-0x51]
  486f16:	mov    eax,DWORD PTR [rbp-0x14c]
  486f1c:	mov    edx,0x1
  486f21:	mov    rsi,rcx
  486f24:	mov    edi,eax
  486f26:	call   0x485df4
  486f2b:	mov    BYTE PTR [rbp-0xc0],0x25
  486f32:	mov    BYTE PTR [rbp-0xbf],0x1
  486f39:	lea    rax,[rbp-0x140]
  486f40:	lea    rdx,[rax+0x22]
  486f44:	lea    rax,[rbp-0xc0]
  486f4b:	add    rax,0x2
  486f4f:	mov    rsi,rdx
  486f52:	mov    rdi,rax
  486f55:	call   0x44b3e8
  486f5a:	lea    rax,[rbp-0xc0]
  486f61:	mov    edx,0x22
  486f66:	mov    rsi,rax
  486f69:	mov    edi,0x1f66120
  486f6e:	call   0x48edfe
  486f73:	mov    edi,0x1f5d5a0
  486f78:	call   0x45b776
  486f7d:	test   rax,rax
  486f80:	sete   al
  486f83:	test   al,al
  486f85:	je     0x4874b7
  486f8b:	mov    eax,DWORD PTR [rbp-0x14c]
  486f91:	mov    r8d,0x3
  486f97:	mov    ecx,0x0
  486f9c:	mov    edx,0x0
  486fa1:	mov    esi,0x135af6e
  486fa6:	mov    edi,eax
  486fa8:	call   0x485e3a
  486fad:	jmp    0x4874c4
  486fb2:	mov    DWORD PTR [rbp-0x58],0x0
  486fb9:	mov    rax,QWORD PTR [rbp-0x158]
  486fc0:	mov    QWORD PTR [rbp-0x28],rax
  486fc4:	mov    ebx,DWORD PTR [rbp-0x14c]
  486fca:	lea    rsi,[rbp-0x58]
  486fce:	mov    rcx,QWORD PTR [rbp-0x160]
  486fd5:	mov    rdx,QWORD PTR [rbp-0x158]
  486fdc:	mov    rax,QWORD PTR [rbp-0x148]
  486fe3:	mov    r8,rsi
  486fe6:	mov    esi,ebx
  486fe8:	mov    rdi,rax
  486feb:	call   0x4880e0
  486ff0:	mov    DWORD PTR [rbp-0x1c],eax
  486ff3:	cmp    DWORD PTR [rbp-0x1c],0x0
  486ff7:	jne    0x4870b6
  486ffd:	mov    edx,DWORD PTR [rbp-0x14c]
  487003:	mov    rax,QWORD PTR [rbp-0x148]
  48700a:	mov    esi,edx
  48700c:	mov    rdi,rax
  48700f:	call   0x48637e
  487014:	mov    rcx,rax
  487017:	mov    rax,QWORD PTR [rip+0x1ad4962]        # 0x1f5b980
  48701e:	mov    edx,DWORD PTR [rbp-0x14c]
  487024:	mov    r8,rcx
  487027:	mov    ecx,edx
  487029:	mov    edx,0x135af78
  48702e:	mov    esi,0x1
  487033:	mov    rdi,rax
  487036:	mov    eax,0x0
  48703b:	call   0x67d8dc
  487040:	mov    rax,QWORD PTR [rbp-0x148]
  487047:	mov    ecx,DWORD PTR [rbp-0x14c]
  48704d:	mov    edx,0x1
  487052:	mov    esi,ecx
  487054:	mov    rdi,rax
  487057:	call   0x49bce0
  48705c:	mov    edx,DWORD PTR [rbp-0x14c]
  487062:	mov    rax,QWORD PTR [rbp-0x148]
  487069:	mov    esi,edx
  48706b:	mov    rdi,rax
  48706e:	call   0x48637e
  487073:	mov    rdx,rax
  487076:	mov    eax,DWORD PTR [rbp-0x14c]
  48707c:	mov    rcx,rdx
  48707f:	mov    edx,eax
  487081:	mov    esi,0x135afc0
  487086:	mov    edi,0x6
  48708b:	mov    eax,0x0
  487090:	call   0xf6029c
  487095:	mov    edx,DWORD PTR [rbp-0x14c]
  48709b:	mov    rax,QWORD PTR [rbp-0x148]
  4870a2:	mov    esi,edx
  4870a4:	mov    rdi,rax
  4870a7:	call   0x4863e4
  4870ac:	mov    eax,0x0
  4870b1:	jmp    0x4874c9
  4870b6:	mov    eax,DWORD PTR [rbp-0x58]
  4870b9:	test   eax,eax
  4870bb:	je     0x4871a0
  4870c1:	mov    rax,QWORD PTR [rip+0x1ad48b8]        # 0x1f5b980
  4870c8:	mov    edx,DWORD PTR [rbp-0x1c]
  4870cb:	mov    esi,edx
  4870cd:	mov    rdi,rax
  4870d0:	call   0x674dcc
  4870d5:	test   eax,eax
  4870d7:	setne  al
  4870da:	test   al,al
  4870dc:	jne    0x4874ba
  4870e2:	mov    edx,DWORD PTR [rbp-0x14c]
  4870e8:	mov    rax,QWORD PTR [rbp-0x148]
  4870ef:	mov    esi,edx
  4870f1:	mov    rdi,rax
  4870f4:	call   0x48643c
  4870f9:	xor    eax,0x1
  4870fc:	test   al,al
  4870fe:	jne    0x4874bd
  487104:	mov    BYTE PTR [rbp-0x59],0x21
  487108:	lea    rcx,[rbp-0x59]
  48710c:	mov    eax,DWORD PTR [rbp-0x14c]
  487112:	mov    edx,0x1
  487117:	mov    rsi,rcx
  48711a:	mov    edi,eax
  48711c:	call   0x485df4
  487121:	xor    eax,0x1
  487124:	test   al,al
  487126:	jne    0x4874c0
  48712c:	mov    eax,DWORD PTR [rbp-0x14c]
  487132:	mov    esi,eax
  487134:	mov    edi,0x135b008
  487139:	mov    eax,0x0
  48713e:	call   0xf5ef64
  487143:	mov    edx,DWORD PTR [rbp-0x14c]
  487149:	mov    rax,QWORD PTR [rbp-0x148]
  487150:	mov    esi,edx
  487152:	mov    rdi,rax
  487155:	call   0x48643c
  48715a:	xor    eax,0x1
  48715d:	test   al,al
  48715f:	jne    0x4874c3
  487165:	mov    rax,QWORD PTR [rbp-0x148]
  48716c:	mov    ecx,DWORD PTR [rbp-0x14c]
  487172:	mov    edx,0x2
  487177:	mov    esi,ecx
  487179:	mov    rdi,rax
  48717c:	call   0x49bc2c
  487181:	mov    rax,QWORD PTR [rbp-0x148]
  487188:	mov    edx,DWORD PTR [rbp-0x1c]
  48718b:	mov    ecx,DWORD PTR [rbp-0x14c]
  487191:	mov    esi,ecx
  487193:	mov    rdi,rax
  487196:	call   0x49bbf8
  48719b:	jmp    0x4873cc
  4871a0:	mov    rax,QWORD PTR [rbp-0x28]
  4871a4:	mov    eax,DWORD PTR [rax+0x1]
  4871a7:	cmp    eax,0x9
  4871aa:	jne    0x48720f
  4871ac:	mov    rax,QWORD PTR [rbp-0x28]
  4871b0:	movzx  eax,WORD PTR [rax+0x5]
  4871b4:	cmp    ax,0xe
  4871b8:	jne    0x48720f
  4871ba:	mov    rax,QWORD PTR [rbp-0x28]
  4871be:	movzx  eax,WORD PTR [rax+0x7]
  4871c2:	cmp    ax,0x9
  4871c6:	jne    0x48720f
  4871c8:	mov    rax,QWORD PTR [rbp-0x28]
  4871cc:	movzx  eax,BYTE PTR [rax+0x9]
  4871d0:	cmp    al,0xe
  4871d2:	jne    0x48720f
  4871d4:	mov    rax,QWORD PTR [rbp-0x148]
  4871db:	mov    ecx,DWORD PTR [rbp-0x14c]
  4871e1:	mov    edx,0x3
  4871e6:	mov    esi,ecx
  4871e8:	mov    rdi,rax
  4871eb:	call   0x49bc2c
  4871f0:	mov    rax,QWORD PTR [rbp-0x148]
  4871f7:	mov    edx,DWORD PTR [rbp-0x1c]
  4871fa:	mov    ecx,DWORD PTR [rbp-0x14c]
  487200:	mov    esi,ecx
  487202:	mov    rdi,rax
  487205:	call   0x49bbf8
  48720a:	jmp    0x4873cc
  48720f:	mov    edx,DWORD PTR [rbp-0x1c]
  487212:	mov    ecx,DWORD PTR [rbp-0x14c]
  487218:	mov    rax,QWORD PTR [rbp-0x148]
  48721f:	mov    esi,ecx
  487221:	mov    rdi,rax
  487224:	call   0x4889ec
  487229:	test   eax,eax
  48722b:	setne  al
  48722e:	test   al,al
  487230:	je     0x487354
  487236:	mov    eax,DWORD PTR [rbp-0x1c]
  487239:	movsxd rcx,eax
  48723c:	lea    rdx,[rbp-0x90]
  487243:	mov    rax,QWORD PTR [rip+0x1ad4736]        # 0x1f5b980
  48724a:	mov    esi,0x2
  48724f:	mov    rdi,rax
  487252:	call   0x675556
  487257:	mov    rax,QWORD PTR [rip+0x1ade6b2]        # 0x1f65910
  48725e:	test   rax,rax
  487261:	je     0x487293
  487263:	mov    rax,QWORD PTR [rip+0x1ade6a6]        # 0x1f65910
  48726a:	mov    rax,QWORD PTR [rax]
  48726d:	add    rax,0x28
  487271:	mov    rax,QWORD PTR [rax]
  487274:	mov    rcx,QWORD PTR [rip+0x1ade695]        # 0x1f65910
  48727b:	lea    rdx,[rbp-0x70]
  48727f:	lea    rbx,[rbp-0x90]
  487286:	mov    rsi,rbx
  487289:	mov    rdi,rcx
  48728c:	call   rax
  48728e:	movzx  eax,al
  487291:	jmp    0x487298
  487293:	mov    eax,0x0
  487298:	mov    DWORD PTR [rbp-0x14],eax
  48729b:	cmp    DWORD PTR [rbp-0x14],0x0
  48729f:	je     0x4872f8
  4872a1:	mov    rax,QWORD PTR [rbp-0x148]
  4872a8:	mov    ecx,DWORD PTR [rbp-0x14c]
  4872ae:	mov    edx,0x1
  4872b3:	mov    esi,ecx
  4872b5:	mov    rdi,rax
  4872b8:	call   0x49bc2c
  4872bd:	mov    rax,QWORD PTR [rbp-0x148]
  4872c4:	mov    edx,DWORD PTR [rbp-0x1c]
  4872c7:	mov    ecx,DWORD PTR [rbp-0x14c]
  4872cd:	mov    esi,ecx
  4872cf:	mov    rdi,rax
  4872d2:	call   0x49bbf8
  4872d7:	mov    ecx,DWORD PTR [rbp-0x14c]
  4872dd:	mov    rax,QWORD PTR [rbp-0x148]
  4872e4:	mov    edx,0x0
  4872e9:	mov    esi,ecx
  4872eb:	mov    rdi,rax
  4872ee:	call   0x488660
  4872f3:	jmp    0x4873cc
  4872f8:	mov    edx,DWORD PTR [rbp-0x14c]
  4872fe:	mov    rax,QWORD PTR [rbp-0x148]
  487305:	mov    esi,edx
  487307:	mov    rdi,rax
  48730a:	call   0x488bee
  48730f:	test   eax,eax
  487311:	setne  al
  487314:	test   al,al
  487316:	je     0x4873cc
  48731c:	mov    rax,QWORD PTR [rbp-0x148]
  487323:	mov    ecx,DWORD PTR [rbp-0x14c]
  487329:	mov    edx,0x2
  48732e:	mov    esi,ecx
  487330:	mov    rdi,rax
  487333:	call   0x49bc2c
  487338:	mov    rax,QWORD PTR [rbp-0x148]
  48733f:	mov    edx,DWORD PTR [rbp-0x1c]
  487342:	mov    ecx,DWORD PTR [rbp-0x14c]
  487348:	mov    esi,ecx
  48734a:	mov    rdi,rax
  48734d:	call   0x49bbf8
  487352:	jmp    0x4873cc
  487354:	mov    rax,QWORD PTR [rbp-0x148]
  48735b:	mov    ecx,DWORD PTR [rbp-0x14c]
  487361:	mov    edx,0x0
  487366:	mov    esi,ecx
  487368:	mov    rdi,rax
  48736b:	call   0x49bc2c
  487370:	mov    rax,QWORD PTR [rbp-0x148]
  487377:	mov    edx,DWORD PTR [rbp-0x1c]
  48737a:	mov    ecx,DWORD PTR [rbp-0x14c]
  487380:	mov    esi,ecx
  487382:	mov    rdi,rax
  487385:	call   0x49bbf8
  48738a:	mov    eax,DWORD PTR [rbp-0x14c]
  487390:	mov    ecx,eax
  487392:	mov    edx,0x135b8c0
  487397:	mov    esi,0x135b020
  48739c:	mov    edi,0x7
  4873a1:	mov    eax,0x0
  4873a6:	call   0xf6029c
  4873ab:	mov    edx,DWORD PTR [rbp-0x14c]
  4873b1:	mov    rax,QWORD PTR [rbp-0x148]
  4873b8:	mov    esi,edx
  4873ba:	mov    rdi,rax
  4873bd:	call   0x4863e4
  4873c2:	mov    eax,0x0
  4873c7:	jmp    0x4874c9
  4873cc:	mov    BYTE PTR [rbp-0xc0],0x0
  4873d3:	mov    BYTE PTR [rbp-0x140],0x0
  4873da:	mov    eax,DWORD PTR [rbp-0x1c]
  4873dd:	movsxd rcx,eax
  4873e0:	lea    rdx,[rbp-0xc0]
  4873e7:	mov    rax,QWORD PTR [rip+0x1ad4592]        # 0x1f5b980
  4873ee:	mov    esi,0x0
  4873f3:	mov    rdi,rax
  4873f6:	call   0x675556
  4873fb:	mov    eax,DWORD PTR [rbp-0x1c]
  4873fe:	movsxd rcx,eax
  487401:	lea    rdx,[rbp-0x140]
  487408:	mov    rax,QWORD PTR [rip+0x1ad4571]        # 0x1f5b980
  48740f:	mov    esi,0x2
  487414:	mov    rdi,rax
  487417:	call   0x675556
  48741c:	mov    eax,DWORD PTR [rbp-0x1c]
  48741f:	movsxd rdx,eax
  487422:	mov    rax,QWORD PTR [rip+0x1ad4557]        # 0x1f5b980
  487429:	mov    ecx,0x0
  48742e:	mov    esi,0x9
  487433:	mov    rdi,rax
  487436:	call   0x675556
  48743b:	mov    DWORD PTR [rbp-0x18],eax
  48743e:	mov    rax,QWORD PTR [rbp-0x148]
  487445:	mov    edx,DWORD PTR [rbp-0x14c]
  48744b:	mov    esi,edx
  48744d:	mov    rdi,rax
  487450:	call   0x49bb9c
  487455:	test   eax,eax
  487457:	je     0x487460
  487459:	mov    eax,0x135b041
  48745e:	jmp    0x487465
  487460:	mov    eax,0x135b049
  487465:	lea    rsi,[rbp-0x140]
  48746c:	mov    ebx,DWORD PTR [rbp-0x14c]
  487472:	mov    edx,DWORD PTR [rbp-0x1c]
  487475:	mov    ecx,DWORD PTR [rbp-0x18]
  487478:	mov    DWORD PTR [rsp+0x8],ecx
  48747c:	lea    rcx,[rbp-0xc0]
  487483:	mov    QWORD PTR [rsp],rcx
  487487:	mov    r9,rsi
  48748a:	mov    r8d,ebx
  48748d:	mov    ecx,edx
  48748f:	mov    rdx,rax
  487492:	mov    esi,0x135b050
  487497:	mov    edi,0x6
  48749c:	mov    eax,0x0
  4874a1:	call   0xf6029c
  4874a6:	jmp    0x4874c4
  4874a8:	nop
  4874a9:	jmp    0x4874c4
  4874ab:	nop
  4874ac:	jmp    0x4874c4
  4874ae:	nop
  4874af:	jmp    0x4874c4
  4874b1:	nop
  4874b2:	jmp    0x4874c4
  4874b4:	nop
  4874b5:	jmp    0x4874c4
  4874b7:	nop
  4874b8:	jmp    0x4874c4
  4874ba:	nop
  4874bb:	jmp    0x4874c4
  4874bd:	nop
  4874be:	jmp    0x4874c4
  4874c0:	nop
  4874c1:	jmp    0x4874c4
  4874c3:	nop
  4874c4:	mov    eax,0x1
  4874c9:	add    rsp,0x160
  4874d0:	pop    rbx
  4874d1:	pop    r12
  4874d3:	leave
  4874d4:	ret
  4874d5:	nop


# ARCHIVE ENTRY: gs-architecture-static-20261003/evidence/network-func-4874d6.asm
; EH range 0x4874d6..0x487664, symbol unnamed
  4874d6:	push   rbp
  4874d7:	mov    rbp,rsp
  4874da:	push   rbx
  4874db:	sub    rsp,0x78
  4874df:	mov    QWORD PTR [rbp-0x58],rdi
  4874e3:	mov    QWORD PTR [rbp-0x60],rsi
  4874e7:	mov    DWORD PTR [rbp-0x64],edx
  4874ea:	mov    QWORD PTR [rbp-0x70],rcx
  4874ee:	mov    QWORD PTR [rbp-0x78],r8
  4874f2:	mov    rax,QWORD PTR [rbp-0x70]
  4874f6:	movzx  eax,BYTE PTR [rax]
  4874f9:	mov    BYTE PTR [rbp-0x41],al
  4874fc:	cmp    BYTE PTR [rbp-0x41],0x6f
  487500:	ja     0x48750c
  487502:	mov    eax,0x0
  487507:	jmp    0x48765d
  48750c:	cmp    DWORD PTR [rbp-0x64],0x0
  487510:	je     0x487519
  487512:	cmp    QWORD PTR [rbp-0x78],0x5
  487517:	ja     0x487523
  487519:	mov    eax,0x1
  48751e:	jmp    0x48765d
  487523:	mov    QWORD PTR [rbp-0x40],0x0
  48752b:	mov    DWORD PTR [rbp-0x30],0x0
  487532:	movzx  eax,BYTE PTR [rbp-0x41]
  487536:	cmp    eax,0x71
  487539:	je     0x487542
  48753b:	cmp    eax,0x72
  48753e:	je     0x487574
  487540:	jmp    0x487589
  487542:	mov    QWORD PTR [rbp-0x40],0x465b0c
  48754a:	mov    BYTE PTR [rbp-0x31],0x26
  48754e:	mov    rsi,QWORD PTR [rbp-0x78]
  487552:	mov    rcx,QWORD PTR [rbp-0x70]
  487556:	mov    edx,DWORD PTR [rbp-0x64]
  487559:	mov    rbx,QWORD PTR [rbp-0x60]
  48755d:	mov    rax,QWORD PTR [rbp-0x58]
  487561:	mov    r8,rsi
  487564:	mov    rsi,rbx
  487567:	mov    rdi,rax
  48756a:	call   0x487664
  48756f:	mov    DWORD PTR [rbp-0x30],eax
  487572:	jmp    0x487593
  487574:	mov    QWORD PTR [rbp-0x40],0x47891c
  48757c:	mov    BYTE PTR [rbp-0x31],0x23
  487580:	mov    DWORD PTR [rbp-0x30],0x1
  487587:	jmp    0x487593
  487589:	mov    eax,0x1
  48758e:	jmp    0x48765d
  487593:	cmp    QWORD PTR [rbp-0x40],0x0
  487598:	je     0x487658
  48759e:	cmp    DWORD PTR [rbp-0x30],0x0
  4875a2:	je     0x487658
  4875a8:	mov    eax,DWORD PTR [rbp-0x64]
  4875ab:	movsxd rdx,eax
  4875ae:	mov    rax,QWORD PTR [rip+0x1ad43cb]        # 0x1f5b980
  4875b5:	mov    ecx,0x0
  4875ba:	mov    esi,0x3
  4875bf:	mov    rdi,rax
  4875c2:	call   0x675556
  4875c7:	mov    DWORD PTR [rbp-0x2c],eax
  4875ca:	mov    rax,QWORD PTR [rbp-0x78]
  4875ce:	add    rax,0x8
  4875d2:	mov    QWORD PTR [rbp-0x28],rax
  4875d6:	mov    rax,QWORD PTR [rbp-0x28]
  4875da:	add    rax,0xf
  4875de:	add    rax,0xf
  4875e2:	shr    rax,0x4
  4875e6:	shl    rax,0x4
  4875ea:	sub    rsp,rax
  4875ed:	mov    rax,rsp
  4875f0:	add    rax,0xf
  4875f4:	shr    rax,0x4
  4875f8:	shl    rax,0x4
  4875fc:	mov    QWORD PTR [rbp-0x20],rax
  487600:	mov    rdx,QWORD PTR [rbp-0x78]
  487604:	mov    rcx,QWORD PTR [rbp-0x70]
  487608:	mov    rax,QWORD PTR [rbp-0x20]
  48760c:	mov    rsi,rcx
  48760f:	mov    rdi,rax
  487612:	call   0x44bfc8
  487617:	mov    rax,QWORD PTR [rbp-0x20]
  48761b:	movzx  edx,BYTE PTR [rbp-0x31]
  48761f:	mov    BYTE PTR [rax],dl
  487621:	mov    rax,QWORD PTR [rbp-0x20]
  487625:	add    rax,QWORD PTR [rbp-0x78]
  487629:	mov    QWORD PTR [rbp-0x18],rax
  48762d:	mov    edx,DWORD PTR [rbp-0x2c]
  487630:	mov    rax,QWORD PTR [rbp-0x18]
  487634:	mov    DWORD PTR [rax],edx
  487636:	mov    rax,QWORD PTR [rbp-0x60]
  48763a:	mov    edx,eax
  48763c:	mov    rax,QWORD PTR [rbp-0x18]
  487640:	mov    DWORD PTR [rax+0x4],edx
  487643:	mov    rax,QWORD PTR [rbp-0x28]
  487647:	mov    ecx,eax
  487649:	mov    rdx,QWORD PTR [rbp-0x20]
  48764d:	mov    rax,QWORD PTR [rbp-0x40]
  487651:	mov    esi,ecx
  487653:	mov    rdi,rdx
  487656:	call   rax
  487658:	mov    eax,0x1
  48765d:	mov    rbx,QWORD PTR [rbp-0x8]
  487661:	leave
  487662:	ret
  487663:	nop


# ARCHIVE ENTRY: gs-architecture-static-20261003/evidence/network-func-487eb6.asm
; EH range 0x487eb6..0x488068, symbol unnamed
  487eb6:	push   rbp
  487eb7:	mov    rbp,rsp
  487eba:	sub    rsp,0x60
  487ebe:	mov    QWORD PTR [rbp-0x48],rdi
  487ec2:	mov    DWORD PTR [rbp-0x4c],esi
  487ec5:	mov    QWORD PTR [rbp-0x58],rdx
  487ec9:	mov    QWORD PTR [rbp-0x60],rcx
  487ecd:	cmp    QWORD PTR [rbp-0x60],0x5
  487ed2:	jne    0x487f93
  487ed8:	mov    rax,QWORD PTR [rbp-0x48]
  487edc:	mov    edx,DWORD PTR [rbp-0x4c]
  487edf:	mov    esi,edx
  487ee1:	mov    rdi,rax
  487ee4:	call   0x45b788
  487ee9:	test   eax,eax
  487eeb:	jle    0x487f0c
  487eed:	mov    rax,QWORD PTR [rbp-0x48]
  487ef1:	mov    edx,DWORD PTR [rbp-0x4c]
  487ef4:	mov    esi,edx
  487ef6:	mov    rdi,rax
  487ef9:	call   0x45b788
  487efe:	cmp    eax,0x707
  487f03:	jg     0x487f0c
  487f05:	mov    eax,0x1
  487f0a:	jmp    0x487f11
  487f0c:	mov    eax,0x0
  487f11:	test   al,al
  487f13:	je     0x487f89
  487f15:	mov    eax,DWORD PTR [rip+0x1ad39f5]        # 0x1f5b910
  487f1b:	mov    DWORD PTR [rbp-0xc],eax
  487f1e:	mov    rax,QWORD PTR [rbp-0x48]
  487f22:	mov    edx,DWORD PTR [rbp-0x4c]
  487f25:	mov    esi,edx
  487f27:	mov    rdi,rax
  487f2a:	call   0x45b788
  487f2f:	mov    ecx,eax
  487f31:	mov    rax,QWORD PTR [rip+0x1ad3a48]        # 0x1f5b980
  487f38:	mov    edx,DWORD PTR [rbp-0xc]
  487f3b:	mov    esi,ecx
  487f3d:	mov    rdi,rax
  487f40:	call   0x67dc66
  487f45:	mov    rax,QWORD PTR [rbp-0x58]
  487f49:	mov    QWORD PTR [rbp-0x8],rax
  487f4d:	mov    rax,QWORD PTR [rbp-0x48]
  487f51:	mov    edx,DWORD PTR [rbp-0x4c]
  487f54:	mov    esi,edx
  487f56:	mov    rdi,rax
  487f59:	call   0x49bd7a
  487f5e:	mov    BYTE PTR [rbp-0x20],0x20
  487f62:	mov    rax,QWORD PTR [rbp-0x8]
  487f66:	mov    eax,DWORD PTR [rax+0x1]
  487f69:	mov    DWORD PTR [rbp-0x1f],eax
  487f6c:	mov    DWORD PTR [rbp-0x1b],0x0
  487f73:	lea    rcx,[rbp-0x20]
  487f77:	mov    eax,DWORD PTR [rbp-0x4c]
  487f7a:	mov    edx,0x9
  487f7f:	mov    rsi,rcx
  487f82:	mov    edi,eax
  487f84:	call   0x485df4
  487f89:	mov    eax,0x1
  487f8e:	jmp    0x488066
  487f93:	mov    edi,0x135b0d8
  487f98:	call   0x44bf68
  487f9d:	mov    rax,QWORD PTR [rbp-0x48]
  487fa1:	mov    ecx,DWORD PTR [rbp-0x4c]
  487fa4:	mov    edx,0x1
  487fa9:	mov    esi,ecx
  487fab:	mov    rdi,rax
  487fae:	call   0x49bce0
  487fb3:	mov    QWORD PTR [rbp-0x40],0x0
  487fbb:	mov    QWORD PTR [rbp-0x38],0x0
  487fc3:	mov    QWORD PTR [rbp-0x30],0x0
  487fcb:	mov    QWORD PTR [rbp-0x28],0x0
  487fd3:	mov    rax,QWORD PTR [rbp-0x48]
  487fd7:	mov    edx,DWORD PTR [rbp-0x4c]
  487fda:	mov    esi,edx
  487fdc:	mov    rdi,rax
  487fdf:	call   0x45b788
  487fe4:	test   eax,eax
  487fe6:	setg   al
  487fe9:	test   al,al
  487feb:	je     0x488019
  487fed:	mov    rax,QWORD PTR [rbp-0x48]
  487ff1:	mov    edx,DWORD PTR [rbp-0x4c]
  487ff4:	mov    esi,edx
  487ff6:	mov    rdi,rax
  487ff9:	call   0x45b788
  487ffe:	movsxd rcx,eax
  488001:	lea    rdx,[rbp-0x40]
  488005:	mov    rax,QWORD PTR [rip+0x1ad3974]        # 0x1f5b980
  48800c:	mov    esi,0x0
  488011:	mov    rdi,rax
  488014:	call   0x675556
  488019:	mov    edx,DWORD PTR [rbp-0x4c]
  48801c:	mov    rax,QWORD PTR [rbp-0x48]
  488020:	mov    esi,edx
  488022:	mov    rdi,rax
  488025:	call   0x48637e
  48802a:	mov    rcx,rax
  48802d:	mov    edx,DWORD PTR [rbp-0x4c]
  488030:	lea    rax,[rbp-0x40]
  488034:	mov    r8,rcx
  488037:	mov    ecx,edx
  488039:	mov    rdx,rax
  48803c:	mov    esi,0x135b110
  488041:	mov    edi,0x6
  488046:	mov    eax,0x0
  48804b:	call   0xf6029c
  488050:	mov    edx,DWORD PTR [rbp-0x4c]
  488053:	mov    rax,QWORD PTR [rbp-0x48]
  488057:	mov    esi,edx
  488059:	mov    rdi,rax
  48805c:	call   0x4863e4
  488061:	mov    eax,0x0
  488066:	leave
  488067:	ret


# ARCHIVE ENTRY: gs-architecture-static-20261003/evidence/network-func-488068.asm
; EH range 0x488068..0x4880b4, symbol unnamed
  488068:	push   rbp
  488069:	mov    rbp,rsp
  48806c:	mov    QWORD PTR [rbp-0x18],rdi
  488070:	mov    DWORD PTR [rbp-0x1c],esi
  488073:	mov    QWORD PTR [rbp-0x28],rdx
  488077:	mov    QWORD PTR [rbp-0x30],rcx
  48807b:	cmp    QWORD PTR [rbp-0x28],0x0
  488080:	je     0x4880ab
  488082:	cmp    QWORD PTR [rbp-0x30],0x5
  488087:	jbe    0x4880ae
  488089:	mov    rax,QWORD PTR [rbp-0x28]
  48808d:	mov    eax,DWORD PTR [rax+0x1]
  488090:	mov    DWORD PTR [rbp-0xc],eax
  488093:	mov    eax,DWORD PTR [rbp-0xc]
  488096:	lea    edx,[rax+0x1]
  488099:	mov    rax,QWORD PTR [rbp-0x30]
  48809d:	cmp    edx,eax
  48809f:	jg     0x4880b1
  4880a1:	mov    rax,QWORD PTR [rbp-0x28]
  4880a5:	mov    QWORD PTR [rbp-0x8],rax
  4880a9:	jmp    0x4880b2
  4880ab:	nop
  4880ac:	jmp    0x4880b2
  4880ae:	nop
  4880af:	jmp    0x4880b2
  4880b1:	nop
  4880b2:	leave
  4880b3:	ret


# ARCHIVE ENTRY: gs-architecture-static-20261003/evidence/network-func-4880b4.asm
; EH range 0x4880b4..0x4880e0, symbol unnamed
  4880b4:	push   rbp
  4880b5:	mov    rbp,rsp
  4880b8:	mov    QWORD PTR [rbp-0x18],rdi
  4880bc:	mov    DWORD PTR [rbp-0x1c],esi
  4880bf:	mov    QWORD PTR [rbp-0x28],rdx
  4880c3:	mov    QWORD PTR [rbp-0x30],rcx
  4880c7:	mov    rax,QWORD PTR [rbp-0x28]
  4880cb:	mov    QWORD PTR [rbp-0x8],rax
  4880cf:	mov    rax,QWORD PTR [rbp-0x8]
  4880d3:	movzx  eax,BYTE PTR [rax]
  4880d6:	cmp    al,0x22
  4880d8:	sete   al
  4880db:	movzx  eax,al
  4880de:	leave
  4880df:	ret


# ARCHIVE ENTRY: gs-architecture-static-20261003/evidence/network-func-4880e0.asm
; EH range 0x4880e0..0x488522, symbol unnamed
  4880e0:	push   rbp
  4880e1:	mov    rbp,rsp
  4880e4:	push   r12
  4880e6:	push   rbx
  4880e7:	sub    rsp,0x120
  4880ee:	mov    QWORD PTR [rbp-0xf8],rdi
  4880f5:	mov    DWORD PTR [rbp-0xfc],esi
  4880fb:	mov    QWORD PTR [rbp-0x108],rdx
  488102:	mov    QWORD PTR [rbp-0x110],rcx
  488109:	mov    QWORD PTR [rbp-0x118],r8
  488110:	mov    rax,QWORD PTR [rbp-0x108]
  488117:	mov    QWORD PTR [rbp-0x38],rax
  48811b:	mov    rax,QWORD PTR [rbp-0x38]
  48811f:	movzx  eax,BYTE PTR [rax]
  488122:	cmp    al,0x21
  488124:	je     0x488130
  488126:	mov    eax,0x0
  48812b:	jmp    0x488516
  488130:	mov    rax,QWORD PTR [rbp-0x108]
  488137:	mov    QWORD PTR [rbp-0x30],rax
  48813b:	mov    rax,QWORD PTR [rbp-0x30]
  48813f:	mov    eax,DWORD PTR [rax+0x1]
  488142:	cmp    eax,0x9
  488145:	jne    0x4881b3
  488147:	mov    rax,QWORD PTR [rbp-0x30]
  48814b:	movzx  eax,WORD PTR [rax+0x5]
  48814f:	cmp    ax,0xe
  488153:	jne    0x4881b3
  488155:	mov    rax,QWORD PTR [rbp-0x30]
  488159:	movzx  eax,WORD PTR [rax+0x7]
  48815d:	cmp    ax,0x9
  488161:	jne    0x4881b3
  488163:	mov    rax,QWORD PTR [rbp-0x30]
  488167:	movzx  eax,BYTE PTR [rax+0x9]
  48816b:	cmp    al,0xe
  48816d:	jne    0x4881b3
  48816f:	mov    edx,DWORD PTR [rbp-0xfc]
  488175:	mov    rax,QWORD PTR [rbp-0xf8]
  48817c:	mov    esi,edx
  48817e:	mov    rdi,rax
  488181:	call   0x48637e
  488186:	mov    rdx,rax
  488189:	mov    rax,QWORD PTR [rbp-0x30]
  48818d:	lea    rbx,[rax+0x11]
  488191:	mov    eax,DWORD PTR [rbp-0xfc]
  488197:	mov    r8,rdx
  48819a:	mov    ecx,eax
  48819c:	mov    rdx,rbx
  48819f:	mov    esi,0x135b15a
  4881a4:	mov    edi,0x3
  4881a9:	mov    eax,0x0
  4881ae:	call   0xf6029c
  4881b3:	mov    edx,DWORD PTR [rbp-0xfc]
  4881b9:	mov    rax,QWORD PTR [rbp-0xf8]
  4881c0:	mov    esi,edx
  4881c2:	mov    rdi,rax
  4881c5:	call   0x48637e
  4881ca:	mov    QWORD PTR [rbp-0x28],rax
  4881ce:	cmp    QWORD PTR [rbp-0x28],0x0
  4881d3:	jne    0x4881df
  4881d5:	mov    eax,0x0
  4881da:	jmp    0x488516
  4881df:	mov    rax,QWORD PTR [rbp-0x28]
  4881e3:	mov    rdi,rax
  4881e6:	call   0x45e704
  4881eb:	mov    DWORD PTR [rbp-0x1c],eax
  4881ee:	lea    rax,[rbp-0x39]
  4881f2:	mov    rdi,rax
  4881f5:	call   0x44be68
  4881fa:	mov    rax,QWORD PTR [rbp-0x30]
  4881fe:	lea    rcx,[rax+0x31]
  488202:	lea    rdx,[rbp-0x39]
  488206:	lea    rax,[rbp-0x50]
  48820a:	mov    rsi,rcx
  48820d:	mov    rdi,rax
  488210:	call   0x44c1c8
  488215:	mov    rax,QWORD PTR [rbp-0x30]
  488219:	lea    rsi,[rax+0x1]
  48821d:	mov    rax,QWORD PTR [rip+0x1ad375c]        # 0x1f5b980
  488224:	lea    rdi,[rbp-0x50]
  488228:	lea    rcx,[rbp-0x54]
  48822c:	mov    edx,DWORD PTR [rbp-0x1c]
  48822f:	mov    ebx,DWORD PTR [rbp-0xfc]
  488235:	mov    r9,rdi
  488238:	mov    r8,rcx
  48823b:	mov    ecx,edx
  48823d:	mov    rdx,rsi
  488240:	mov    esi,ebx
  488242:	mov    rdi,rax
  488245:	call   0x67b924
  48824a:	mov    DWORD PTR [rbp-0x18],eax
  48824d:	lea    rax,[rbp-0x50]
  488251:	mov    rdi,rax
  488254:	call   0x44c1a8
  488259:	jmp    0x488293
  48825b:	mov    ebx,edx
  48825d:	mov    r12,rax
  488260:	lea    rax,[rbp-0x50]
  488264:	mov    rdi,rax
  488267:	call   0x44c1a8
  48826c:	mov    rax,r12
  48826f:	movsxd rdx,ebx
  488272:	jmp    0x488274
  488274:	mov    ebx,edx
  488276:	mov    r12,rax
  488279:	lea    rax,[rbp-0x39]
  48827d:	mov    rdi,rax
  488280:	call   0x44c2d8
  488285:	mov    rax,r12
  488288:	movsxd rdx,ebx
  48828b:	mov    rdi,rax
  48828e:	call   0x44b828
  488293:	lea    rax,[rbp-0x39]
  488297:	mov    rdi,rax
  48829a:	call   0x44c2d8
  48829f:	cmp    DWORD PTR [rbp-0x18],0x0
  4882a3:	je     0x4884ac
  4882a9:	mov    rax,QWORD PTR [rbp-0x118]
  4882b0:	mov    DWORD PTR [rax],0x0
  4882b6:	mov    edx,DWORD PTR [rbp-0xfc]
  4882bc:	mov    rax,QWORD PTR [rbp-0xf8]
  4882c3:	mov    esi,edx
  4882c5:	mov    rdi,rax
  4882c8:	call   0x49be1c
  4882cd:	mov    eax,DWORD PTR [rbp-0x18]
  4882d0:	movsxd rdx,eax
  4882d3:	mov    rax,QWORD PTR [rip+0x1ad36a6]        # 0x1f5b980
  4882da:	mov    ecx,0x0
  4882df:	mov    esi,0x8
  4882e4:	mov    rdi,rax
  4882e7:	call   0x675556
  4882ec:	test   eax,eax
  4882ee:	setne  al
  4882f1:	mov    BYTE PTR [rbp-0x11],al
  4882f4:	mov    BYTE PTR [rbp-0xb0],0x23
  4882fb:	mov    eax,DWORD PTR [rbp-0x18]
  4882fe:	movsxd rdx,eax
  488301:	lea    rax,[rbp-0xb0]
  488308:	lea    rbx,[rax+0x1]
  48830c:	mov    rax,QWORD PTR [rip+0x1ad366d]        # 0x1f5b980
  488313:	mov    rcx,rdx
  488316:	mov    rdx,rbx
  488319:	mov    esi,0x2
  48831e:	mov    rdi,rax
  488321:	call   0x675556
  488326:	mov    rax,QWORD PTR [rip+0x1ad3653]        # 0x1f5b980
  48832d:	lea    rdx,[rbp-0xb0]
  488334:	lea    rcx,[rdx+0x1]
  488338:	mov    edx,DWORD PTR [rbp-0x18]
  48833b:	mov    r8,rcx
  48833e:	mov    ecx,edx
  488340:	mov    edx,0x135b178
  488345:	mov    esi,0x0
  48834a:	mov    rdi,rax
  48834d:	mov    eax,0x0
  488352:	call   0x67d8dc
  488357:	mov    eax,DWORD PTR [rbp-0x18]
  48835a:	movsxd rcx,eax
  48835d:	lea    rdx,[rbp-0x80]
  488361:	mov    rax,QWORD PTR [rip+0x1ad3618]        # 0x1f5b980
  488368:	mov    esi,0x0
  48836d:	mov    rdi,rax
  488370:	call   0x675556
  488375:	mov    rax,QWORD PTR [rbp-0x30]
  488379:	lea    r12,[rax+0x31]
  48837d:	mov    edx,DWORD PTR [rbp-0xfc]
  488383:	mov    rax,QWORD PTR [rbp-0xf8]
  48838a:	mov    esi,edx
  48838c:	mov    rdi,rax
  48838f:	call   0x48637e
  488394:	mov    rdx,rax
  488397:	lea    rbx,[rbp-0x80]
  48839b:	lea    rax,[rbp-0xb0]
  4883a2:	lea    rcx,[rax+0x1]
  4883a6:	mov    eax,DWORD PTR [rbp-0x18]
  4883a9:	mov    QWORD PTR [rsp],r12
  4883ad:	mov    r9,rdx
  4883b0:	mov    r8,rbx
  4883b3:	mov    edx,eax
  4883b5:	mov    esi,0x135b1a8
  4883ba:	mov    edi,0x6
  4883bf:	mov    eax,0x0
  4883c4:	call   0xf6029c
  4883c9:	mov    edx,DWORD PTR [rbp-0xfc]
  4883cf:	mov    rax,QWORD PTR [rbp-0xf8]
  4883d6:	mov    esi,edx
  4883d8:	mov    rdi,rax
  4883db:	call   0x48637e
  4883e0:	mov    rcx,rax
  4883e3:	lea    rax,[rbp-0xf0]
  4883ea:	mov    edx,0x10
  4883ef:	mov    rsi,rcx
  4883f2:	mov    rdi,rax
  4883f5:	call   0x44b008
  4883fa:	mov    BYTE PTR [rbp-0xe1],0x0
  488401:	lea    rax,[rbp-0xf0]
  488408:	mov    esi,0x135b1e3
  48840d:	mov    rdi,rax
  488410:	call   0x44b208
  488415:	mov    rax,QWORD PTR [rbp-0x30]
  488419:	lea    rcx,[rax+0x31]
  48841d:	lea    rax,[rbp-0xf0]
  488424:	add    rax,0x10
  488428:	mov    edx,0x10
  48842d:	mov    rsi,rcx
  488430:	mov    rdi,rax
  488433:	call   0x44b008
  488438:	mov    BYTE PTR [rbp-0xd1],0x0
  48843f:	mov    rax,QWORD PTR [rbp-0x30]
  488443:	lea    rcx,[rax+0x41]
  488447:	lea    rax,[rbp-0xf0]
  48844e:	add    rax,0x20
  488452:	mov    edx,0x20
  488457:	mov    rsi,rcx
  48845a:	mov    rdi,rax
  48845d:	call   0x44bfc8
  488462:	mov    eax,DWORD PTR [rbp-0x18]
  488465:	movsxd rcx,eax
  488468:	lea    rdx,[rbp-0xf0]
  48846f:	mov    rax,QWORD PTR [rip+0x1ad350a]        # 0x1f5b980
  488476:	mov    esi,0x35
  48847b:	mov    rdi,rax
  48847e:	call   0x676a16
  488483:	movzx  eax,BYTE PTR [rbp-0x11]
  488487:	xor    eax,0x1
  48848a:	test   al,al
  48848c:	je     0x4884a7
  48848e:	lea    rax,[rbp-0xb0]
  488495:	mov    edx,0x21
  48849a:	mov    rsi,rax
  48849d:	mov    edi,0x1f64f80
  4884a2:	call   0x47f46e
  4884a7:	mov    eax,DWORD PTR [rbp-0x18]
  4884aa:	jmp    0x488516
  4884ac:	mov    rax,QWORD PTR [rbp-0x30]
  4884b0:	lea    rdx,[rax+0x1]
  4884b4:	mov    rax,QWORD PTR [rip+0x1ad34c5]        # 0x1f5b980
  4884bb:	mov    ecx,DWORD PTR [rbp-0xfc]
  4884c1:	mov    esi,ecx
  4884c3:	mov    rdi,rax
  4884c6:	call   0x674d94
  4884cb:	mov    DWORD PTR [rbp-0x18],eax
  4884ce:	cmp    DWORD PTR [rbp-0x18],0x0
  4884d2:	je     0x488511
  4884d4:	mov    edx,DWORD PTR [rbp-0xfc]
  4884da:	mov    rax,QWORD PTR [rbp-0xf8]
  4884e1:	mov    esi,edx
  4884e3:	mov    rdi,rax
  4884e6:	call   0x49be1c
  4884eb:	mov    rax,QWORD PTR [rbp-0x118]
  4884f2:	mov    DWORD PTR [rax],0x1
  4884f8:	mov    eax,DWORD PTR [rbp-0x18]
  4884fb:	mov    esi,eax
  4884fd:	mov    edi,0x135b1e8
  488502:	mov    eax,0x0
  488507:	call   0x44ae68
  48850c:	mov    eax,DWORD PTR [rbp-0x18]
  48850f:	jmp    0x488516
  488511:	mov    eax,0x0
  488516:	add    rsp,0x120
  48851d:	pop    rbx
  48851e:	pop    r12
  488520:	leave
  488521:	ret


# ARCHIVE ENTRY: gs-architecture-static-20261003/evidence/network-func-488522.asm
; EH range 0x488522..0x488660, symbol unnamed
  488522:	push   rbp
  488523:	mov    rbp,rsp
  488526:	push   rbx
  488527:	sub    rsp,0x68
  48852b:	mov    QWORD PTR [rbp-0x58],rdi
  48852f:	mov    DWORD PTR [rbp-0x5c],esi
  488532:	mov    QWORD PTR [rbp-0x68],rdx
  488536:	mov    QWORD PTR [rbp-0x70],rcx
  48853a:	mov    rax,QWORD PTR [rbp-0x68]
  48853e:	mov    QWORD PTR [rbp-0x28],rax
  488542:	mov    rax,QWORD PTR [rbp-0x28]
  488546:	movzx  eax,BYTE PTR [rax]
  488549:	cmp    al,0x5d
  48854b:	jne    0x48856d
  48854d:	mov    ecx,DWORD PTR [rbp-0x5c]
  488550:	mov    rax,QWORD PTR [rbp-0x58]
  488554:	mov    edx,0x0
  488559:	mov    esi,ecx
  48855b:	mov    rdi,rax
  48855e:	call   0x488796
  488563:	mov    eax,0x0
  488568:	jmp    0x488658
  48856d:	mov    rax,QWORD PTR [rbp-0x28]
  488571:	movzx  eax,BYTE PTR [rax]
  488574:	cmp    al,0x5e
  488576:	jne    0x488653
  48857c:	mov    rax,QWORD PTR [rbp-0x68]
  488580:	mov    QWORD PTR [rbp-0x20],rax
  488584:	mov    edx,DWORD PTR [rbp-0x5c]
  488587:	mov    rax,QWORD PTR [rbp-0x58]
  48858b:	mov    esi,edx
  48858d:	mov    rdi,rax
  488590:	call   0x45b788
  488595:	mov    DWORD PTR [rbp-0x14],eax
  488598:	mov    eax,DWORD PTR [rbp-0x14]
  48859b:	movsxd rcx,eax
  48859e:	lea    rdx,[rbp-0x50]
  4885a2:	mov    rax,QWORD PTR [rip+0x1ad33d7]        # 0x1f5b980
  4885a9:	mov    esi,0x2
  4885ae:	mov    rdi,rax
  4885b1:	call   0x675556
  4885b6:	mov    DWORD PTR [rbp-0x2c],0x0
  4885bd:	mov    rax,QWORD PTR [rip+0x1add34c]        # 0x1f65910
  4885c4:	test   rax,rax
  4885c7:	je     0x488607
  4885c9:	mov    rax,QWORD PTR [rip+0x1add340]        # 0x1f65910
  4885d0:	mov    rax,QWORD PTR [rax]
  4885d3:	add    rax,0x20
  4885d7:	mov    rax,QWORD PTR [rax]
  4885da:	mov    rdx,QWORD PTR [rbp-0x20]
  4885de:	lea    rdi,[rdx+0x1]
  4885e2:	mov    rbx,QWORD PTR [rip+0x1add327]        # 0x1f65910
  4885e9:	lea    rdx,[rbp-0x2c]
  4885ed:	lea    rsi,[rbp-0x50]
  4885f1:	mov    rcx,rdx
  4885f4:	mov    rdx,rdi
  4885f7:	mov    rdi,rbx
  4885fa:	call   rax
  4885fc:	test   al,al
  4885fe:	je     0x488607
  488600:	mov    eax,0x1
  488605:	jmp    0x48860c
  488607:	mov    eax,0x0
  48860c:	test   al,al
  48860e:	je     0x488617
  488610:	mov    eax,0x1
  488615:	jmp    0x488658
  488617:	mov    eax,DWORD PTR [rbp-0x2c]
  48861a:	test   eax,eax
  48861c:	jne    0x488636
  48861e:	mov    ecx,DWORD PTR [rbp-0x5c]
  488621:	mov    rax,QWORD PTR [rbp-0x58]
  488625:	mov    edx,0x1
  48862a:	mov    esi,ecx
  48862c:	mov    rdi,rax
  48862f:	call   0x49bde8
  488634:	jmp    0x48864c
  488636:	mov    ecx,DWORD PTR [rbp-0x5c]
  488639:	mov    rax,QWORD PTR [rbp-0x58]
  48863d:	mov    edx,0x1
  488642:	mov    esi,ecx
  488644:	mov    rdi,rax
  488647:	call   0x488660
  48864c:	mov    eax,0x0
  488651:	jmp    0x488658
  488653:	mov    eax,0x0
  488658:	add    rsp,0x68
  48865c:	pop    rbx
  48865d:	leave
  48865e:	ret
  48865f:	nop


# ARCHIVE ENTRY: gs-architecture-static-20261003/evidence/network-func-4889ec.asm
; EH range 0x4889ec..0x488bee, symbol unnamed
  4889ec:	push   rbp
  4889ed:	mov    rbp,rsp
  4889f0:	push   rbx
  4889f1:	sub    rsp,0x48
  4889f5:	mov    QWORD PTR [rbp-0x48],rdi
  4889f9:	mov    DWORD PTR [rbp-0x4c],esi
  4889fc:	mov    DWORD PTR [rbp-0x50],edx
  4889ff:	mov    DWORD PTR [rbp-0x18],0x0
  488a06:	mov    DWORD PTR [rbp-0x1c],0x0
  488a0d:	mov    DWORD PTR [rbp-0x20],0x0
  488a14:	mov    DWORD PTR [rbp-0x14],0x0
  488a1b:	jmp    0x488a1e
  488a1d:	nop
  488a1e:	mov    eax,DWORD PTR [rbp-0x1c]
  488a21:	cmp    eax,0xb
  488a24:	sete   al
  488a27:	movzx  eax,al
  488a2a:	mov    DWORD PTR [rbp-0x14],eax
  488a2d:	mov    rax,QWORD PTR [rip+0x1ad2f4c]        # 0x1f5b980
  488a34:	lea    rsi,[rbp-0x20]
  488a38:	lea    rcx,[rbp-0x1c]
  488a3c:	mov    edx,DWORD PTR [rbp-0x14]
  488a3f:	mov    ebx,DWORD PTR [rbp-0x50]
  488a42:	mov    r8,rsi
  488a45:	mov    esi,ebx
  488a47:	mov    rdi,rax
  488a4a:	call   0x674478
  488a4f:	mov    DWORD PTR [rbp-0x18],eax
  488a52:	cmp    DWORD PTR [rbp-0x18],0x0
  488a56:	jne    0x488b0c
  488a5c:	mov    eax,DWORD PTR [rbp-0x1c]
  488a5f:	mov    esi,eax
  488a61:	mov    edi,0x135b220
  488a66:	mov    eax,0x0
  488a6b:	call   0x44ae68
  488a70:	mov    rax,QWORD PTR [rbp-0x48]
  488a74:	mov    ecx,DWORD PTR [rbp-0x4c]
  488a77:	mov    edx,0x1
  488a7c:	mov    esi,ecx
  488a7e:	mov    rdi,rax
  488a81:	call   0x49bce0
  488a86:	mov    QWORD PTR [rbp-0x40],0x0
  488a8e:	mov    QWORD PTR [rbp-0x38],0x0
  488a96:	mov    QWORD PTR [rbp-0x30],0x0
  488a9e:	mov    QWORD PTR [rbp-0x28],0x0
  488aa6:	cmp    DWORD PTR [rbp-0x50],0x0
  488aaa:	jle    0x488aca
  488aac:	mov    eax,DWORD PTR [rbp-0x50]
  488aaf:	movsxd rcx,eax
  488ab2:	lea    rdx,[rbp-0x40]
  488ab6:	mov    rax,QWORD PTR [rip+0x1ad2ec3]        # 0x1f5b980
  488abd:	mov    esi,0x0
  488ac2:	mov    rdi,rax
  488ac5:	call   0x675556
  488aca:	mov    ebx,DWORD PTR [rbp-0x1c]
  488acd:	mov    edx,DWORD PTR [rbp-0x4c]
  488ad0:	mov    rax,QWORD PTR [rbp-0x48]
  488ad4:	mov    esi,edx
  488ad6:	mov    rdi,rax
  488ad9:	call   0x48637e
  488ade:	mov    rcx,rax
  488ae1:	mov    edx,DWORD PTR [rbp-0x4c]
  488ae4:	lea    rax,[rbp-0x40]
  488ae8:	mov    r9d,ebx
  488aeb:	mov    r8,rcx
  488aee:	mov    ecx,edx
  488af0:	mov    rdx,rax
  488af3:	mov    esi,0x135b248
  488af8:	mov    edi,0x6
  488afd:	mov    eax,0x0
  488b02:	call   0xf6029c
  488b07:	jmp    0x488be3
  488b0c:	cmp    DWORD PTR [rbp-0x14],0x0
  488b10:	je     0x488a1d
  488b16:	mov    rax,QWORD PTR [rbp-0x48]
  488b1a:	mov    ecx,DWORD PTR [rbp-0x4c]
  488b1d:	mov    edx,0x2
  488b22:	mov    esi,ecx
  488b24:	mov    rdi,rax
  488b27:	call   0x49bc2c
  488b2c:	mov    edx,DWORD PTR [rbp-0x4c]
  488b2f:	mov    rax,QWORD PTR [rbp-0x48]
  488b33:	mov    esi,edx
  488b35:	mov    rdi,rax
  488b38:	call   0x48643c
  488b3d:	xor    eax,0x1
  488b40:	test   al,al
  488b42:	je     0x488be2
  488b48:	mov    DWORD PTR [rbp-0x18],0x0
  488b4f:	mov    rax,QWORD PTR [rbp-0x48]
  488b53:	mov    ecx,DWORD PTR [rbp-0x4c]
  488b56:	mov    edx,0x1
  488b5b:	mov    esi,ecx
  488b5d:	mov    rdi,rax
  488b60:	call   0x49bce0
  488b65:	mov    QWORD PTR [rbp-0x40],0x0
  488b6d:	mov    QWORD PTR [rbp-0x38],0x0
  488b75:	mov    QWORD PTR [rbp-0x30],0x0
  488b7d:	mov    QWORD PTR [rbp-0x28],0x0
  488b85:	cmp    DWORD PTR [rbp-0x50],0x0
  488b89:	jle    0x488ba9
  488b8b:	mov    eax,DWORD PTR [rbp-0x50]
  488b8e:	movsxd rcx,eax
  488b91:	lea    rdx,[rbp-0x40]
  488b95:	mov    rax,QWORD PTR [rip+0x1ad2de4]        # 0x1f5b980
  488b9c:	mov    esi,0x0
  488ba1:	mov    rdi,rax
  488ba4:	call   0x675556
  488ba9:	mov    edx,DWORD PTR [rbp-0x4c]
  488bac:	mov    rax,QWORD PTR [rbp-0x48]
  488bb0:	mov    esi,edx
  488bb2:	mov    rdi,rax
  488bb5:	call   0x48637e
  488bba:	mov    rcx,rax
  488bbd:	mov    edx,DWORD PTR [rbp-0x4c]
  488bc0:	lea    rax,[rbp-0x40]
  488bc4:	mov    r8,rcx
  488bc7:	mov    ecx,edx
  488bc9:	mov    rdx,rax
  488bcc:	mov    esi,0x135b2a0
  488bd1:	mov    edi,0x6
  488bd6:	mov    eax,0x0
  488bdb:	call   0xf6029c
  488be0:	jmp    0x488be3
  488be2:	nop
  488be3:	mov    eax,DWORD PTR [rbp-0x18]
  488be6:	add    rsp,0x48
  488bea:	pop    rbx
  488beb:	leave
  488bec:	ret
  488bed:	nop


# ARCHIVE ENTRY: gs-architecture-static-20261003/evidence/network-func-488bee.asm
; EH range 0x488bee..0x488dab, symbol unnamed
  488bee:	push   rbp
  488bef:	mov    rbp,rsp
  488bf2:	sub    rsp,0x40
  488bf6:	mov    QWORD PTR [rbp-0x38],rdi
  488bfa:	mov    DWORD PTR [rbp-0x3c],esi
  488bfd:	mov    DWORD PTR [rbp-0x8],0x1
  488c04:	mov    BYTE PTR [rbp-0x9],0x21
  488c08:	mov    rax,QWORD PTR [rbp-0x38]
  488c0c:	mov    edx,DWORD PTR [rbp-0x3c]
  488c0f:	mov    esi,edx
  488c11:	mov    rdi,rax
  488c14:	call   0x45b788
  488c19:	mov    DWORD PTR [rbp-0x4],eax
  488c1c:	lea    rcx,[rbp-0x9]
  488c20:	mov    eax,DWORD PTR [rbp-0x3c]
  488c23:	mov    edx,0x1
  488c28:	mov    rsi,rcx
  488c2b:	mov    edi,eax
  488c2d:	call   0x485df4
  488c32:	xor    eax,0x1
  488c35:	test   al,al
  488c37:	je     0x488cdc
  488c3d:	mov    DWORD PTR [rbp-0x8],0x0
  488c44:	mov    rax,QWORD PTR [rbp-0x38]
  488c48:	mov    ecx,DWORD PTR [rbp-0x3c]
  488c4b:	mov    edx,0x1
  488c50:	mov    esi,ecx
  488c52:	mov    rdi,rax
  488c55:	call   0x49bce0
  488c5a:	mov    QWORD PTR [rbp-0x30],0x0
  488c62:	mov    QWORD PTR [rbp-0x28],0x0
  488c6a:	mov    QWORD PTR [rbp-0x20],0x0
  488c72:	mov    QWORD PTR [rbp-0x18],0x0
  488c7a:	cmp    DWORD PTR [rbp-0x4],0x0
  488c7e:	jle    0x488c9e
  488c80:	mov    eax,DWORD PTR [rbp-0x4]
  488c83:	movsxd rcx,eax
  488c86:	lea    rdx,[rbp-0x30]
  488c8a:	mov    rax,QWORD PTR [rip+0x1ad2cef]        # 0x1f5b980
  488c91:	mov    esi,0x0
  488c96:	mov    rdi,rax
  488c99:	call   0x675556
  488c9e:	mov    edx,DWORD PTR [rbp-0x3c]
  488ca1:	mov    rax,QWORD PTR [rbp-0x38]
  488ca5:	mov    esi,edx
  488ca7:	mov    rdi,rax
  488caa:	call   0x48637e
  488caf:	mov    rcx,rax
  488cb2:	mov    edx,DWORD PTR [rbp-0x3c]
  488cb5:	lea    rax,[rbp-0x30]
  488cb9:	mov    r8,rcx
  488cbc:	mov    ecx,edx
  488cbe:	mov    rdx,rax
  488cc1:	mov    esi,0x135b2f0
  488cc6:	mov    edi,0x6
  488ccb:	mov    eax,0x0
  488cd0:	call   0xf6029c
  488cd5:	mov    DWORD PTR [rbp-0x8],0x0
  488cdc:	cmp    DWORD PTR [rbp-0x8],0x0
  488ce0:	je     0x488cfa
  488ce2:	mov    edx,DWORD PTR [rbp-0x3c]
  488ce5:	mov    rax,QWORD PTR [rbp-0x38]
  488ce9:	mov    esi,edx
  488ceb:	mov    rdi,rax
  488cee:	call   0x48643c
  488cf3:	xor    eax,0x1
  488cf6:	test   al,al
  488cf8:	je     0x488d01
  488cfa:	mov    eax,0x1
  488cff:	jmp    0x488d06
  488d01:	mov    eax,0x0
  488d06:	test   al,al
  488d08:	je     0x488da6
  488d0e:	mov    DWORD PTR [rbp-0x8],0x0
  488d15:	mov    rax,QWORD PTR [rbp-0x38]
  488d19:	mov    ecx,DWORD PTR [rbp-0x3c]
  488d1c:	mov    edx,0x1
  488d21:	mov    esi,ecx
  488d23:	mov    rdi,rax
  488d26:	call   0x49bce0
  488d2b:	mov    QWORD PTR [rbp-0x30],0x0
  488d33:	mov    QWORD PTR [rbp-0x28],0x0
  488d3b:	mov    QWORD PTR [rbp-0x20],0x0
  488d43:	mov    QWORD PTR [rbp-0x18],0x0
  488d4b:	cmp    DWORD PTR [rbp-0x4],0x0
  488d4f:	jle    0x488d6f
  488d51:	mov    eax,DWORD PTR [rbp-0x4]
  488d54:	movsxd rcx,eax
  488d57:	lea    rdx,[rbp-0x30]
  488d5b:	mov    rax,QWORD PTR [rip+0x1ad2c1e]        # 0x1f5b980
  488d62:	mov    esi,0x0
  488d67:	mov    rdi,rax
  488d6a:	call   0x675556
  488d6f:	mov    edx,DWORD PTR [rbp-0x3c]
  488d72:	mov    rax,QWORD PTR [rbp-0x38]
  488d76:	mov    esi,edx
  488d78:	mov    rdi,rax
  488d7b:	call   0x48637e
  488d80:	mov    rcx,rax
  488d83:	mov    edx,DWORD PTR [rbp-0x3c]
  488d86:	lea    rax,[rbp-0x30]
  488d8a:	mov    r8,rcx
  488d8d:	mov    ecx,edx
  488d8f:	mov    rdx,rax
  488d92:	mov    esi,0x135b348
  488d97:	mov    edi,0x6
  488d9c:	mov    eax,0x0
  488da1:	call   0xf6029c
  488da6:	mov    eax,DWORD PTR [rbp-0x8]
  488da9:	leave
  488daa:	ret


# ARCHIVE ENTRY: gs-architecture-static-20261003/evidence/network-func-49bb9c.asm
; EH range 0x49bb9c..0x49bbca, symbol unnamed
  49bb9c:	push   rbp
  49bb9d:	mov    rbp,rsp
  49bba0:	mov    QWORD PTR [rbp-0x8],rdi
  49bba4:	mov    DWORD PTR [rbp-0xc],esi
  49bba7:	mov    rax,QWORD PTR [rbp-0x8]
  49bbab:	mov    rdx,QWORD PTR [rax]
  49bbae:	mov    eax,DWORD PTR [rbp-0xc]
  49bbb1:	cdqe
  49bbb3:	shl    rax,0x3
  49bbb7:	mov    rcx,rax
  49bbba:	shl    rcx,0x4
  49bbbe:	add    rax,rcx
  49bbc1:	lea    rax,[rdx+rax*1]
  49bbc5:	mov    eax,DWORD PTR [rax+0x60]
  49bbc8:	leave
  49bbc9:	ret


# ARCHIVE ENTRY: gs-architecture-static-20261003/evidence/network-func-49bbf8.asm
; EH range 0x49bbf8..0x49bc2c, symbol unnamed
  49bbf8:	push   rbp
  49bbf9:	mov    rbp,rsp
  49bbfc:	mov    QWORD PTR [rbp-0x8],rdi
  49bc00:	mov    DWORD PTR [rbp-0xc],esi
  49bc03:	mov    DWORD PTR [rbp-0x10],edx
  49bc06:	mov    rax,QWORD PTR [rbp-0x8]
  49bc0a:	mov    rdx,QWORD PTR [rax]
  49bc0d:	mov    eax,DWORD PTR [rbp-0xc]
  49bc10:	cdqe
  49bc12:	shl    rax,0x3
  49bc16:	mov    rcx,rax
  49bc19:	shl    rcx,0x4
  49bc1d:	add    rax,rcx
  49bc20:	add    rdx,rax
  49bc23:	mov    eax,DWORD PTR [rbp-0x10]
  49bc26:	mov    DWORD PTR [rdx+0x5c],eax
  49bc29:	leave
  49bc2a:	ret
  49bc2b:	nop


# ARCHIVE ENTRY: gs-architecture-static-20261003/evidence/network-func-49bc2c.asm
; EH range 0x49bc2c..0x49bc60, symbol unnamed
  49bc2c:	push   rbp
  49bc2d:	mov    rbp,rsp
  49bc30:	mov    QWORD PTR [rbp-0x8],rdi
  49bc34:	mov    DWORD PTR [rbp-0xc],esi
  49bc37:	mov    DWORD PTR [rbp-0x10],edx
  49bc3a:	mov    rax,QWORD PTR [rbp-0x8]
  49bc3e:	mov    rdx,QWORD PTR [rax]
  49bc41:	mov    eax,DWORD PTR [rbp-0xc]
  49bc44:	cdqe
  49bc46:	shl    rax,0x3
  49bc4a:	mov    rcx,rax
  49bc4d:	shl    rcx,0x4
  49bc51:	add    rax,rcx
  49bc54:	add    rdx,rax
  49bc57:	mov    eax,DWORD PTR [rbp-0x10]
  49bc5a:	mov    DWORD PTR [rdx+0x60],eax
  49bc5d:	leave
  49bc5e:	ret
  49bc5f:	nop


# ARCHIVE ENTRY: gs-architecture-static-20261003/evidence/network-func-49c282.asm
; EH range 0x49c282..0x49c552, symbol unnamed
  49c282:	push   rbp
  49c283:	mov    rbp,rsp
  49c286:	push   rbx
  49c287:	sub    rsp,0x38
  49c28b:	mov    QWORD PTR [rbp-0x28],rdi
  49c28f:	mov    QWORD PTR [rbp-0x30],rsi
  49c293:	mov    QWORD PTR [rbp-0x38],rdx
  49c297:	mov    DWORD PTR [rbp-0x14],0x0
  49c29e:	cmp    QWORD PTR [rbp-0x30],0x0
  49c2a3:	jne    0x49c2af
  49c2a5:	mov    eax,0x0
  49c2aa:	jmp    0x49c54a
  49c2af:	mov    rax,QWORD PTR [rbp-0x28]
  49c2b3:	add    rax,0x18
  49c2b7:	mov    esi,0x1
  49c2bc:	mov    rdi,rax
  49c2bf:	call   0xf61386
  49c2c4:	mov    DWORD PTR [rbp-0x14],eax
  49c2c7:	cmp    DWORD PTR [rbp-0x14],0x0
  49c2cb:	jne    0x49c31e
  49c2cd:	mov    rax,QWORD PTR [rbp-0x28]
  49c2d1:	add    rax,0x18
  49c2d5:	mov    rdi,rax
  49c2d8:	call   0x4a2734
  49c2dd:	mov    ecx,eax
  49c2df:	mov    edx,0x135cdb8
  49c2e4:	mov    esi,0x135c708
  49c2e9:	mov    edi,0x4
  49c2ee:	mov    eax,0x0
  49c2f3:	call   0xf6029c
  49c2f8:	mov    rax,QWORD PTR [rbp-0x30]
  49c2fc:	mov    rax,QWORD PTR [rax]
  49c2ff:	add    rax,0x50
  49c303:	mov    rax,QWORD PTR [rax]
  49c306:	mov    rdx,QWORD PTR [rbp-0x30]
  49c30a:	mov    esi,0xf423f
  49c30f:	mov    rdi,rdx
  49c312:	call   rax
  49c314:	mov    eax,0x0
  49c319:	jmp    0x49c54a
  49c31e:	mov    eax,DWORD PTR [rbp-0x14]
  49c321:	lea    edx,[rax-0x1]
  49c324:	mov    rax,QWORD PTR [rbp-0x38]
  49c328:	mov    DWORD PTR [rax],edx
  49c32a:	mov    rax,QWORD PTR [rbp-0x28]
  49c32e:	mov    rdx,QWORD PTR [rax]
  49c331:	mov    rax,QWORD PTR [rbp-0x38]
  49c335:	mov    eax,DWORD PTR [rax]
  49c337:	cdqe
  49c339:	shl    rax,0x3
  49c33d:	mov    rcx,rax
  49c340:	shl    rcx,0x4
  49c344:	add    rax,rcx
  49c347:	lea    rax,[rdx+rax*1]
  49c34b:	mov    DWORD PTR [rax+0x60],0x0
  49c352:	mov    rax,QWORD PTR [rbp-0x28]
  49c356:	mov    rdx,QWORD PTR [rax]
  49c359:	mov    rax,QWORD PTR [rbp-0x38]
  49c35d:	mov    eax,DWORD PTR [rax]
  49c35f:	cdqe
  49c361:	shl    rax,0x3
  49c365:	mov    rcx,rax
  49c368:	shl    rcx,0x4
  49c36c:	add    rax,rcx
  49c36f:	lea    rax,[rdx+rax*1]
  49c373:	mov    DWORD PTR [rax+0x5c],0x0
  49c37a:	mov    rax,QWORD PTR [rbp-0x28]
  49c37e:	mov    rdx,QWORD PTR [rax]
  49c381:	mov    rax,QWORD PTR [rbp-0x38]
  49c385:	mov    eax,DWORD PTR [rax]
  49c387:	cdqe
  49c389:	shl    rax,0x3
  49c38d:	mov    rcx,rax
  49c390:	shl    rcx,0x4
  49c394:	add    rax,rcx
  49c397:	lea    rax,[rdx+rax*1]
  49c39b:	mov    DWORD PTR [rax+0x68],0x0
  49c3a2:	mov    rax,QWORD PTR [rbp-0x28]
  49c3a6:	mov    rdx,QWORD PTR [rax]
  49c3a9:	mov    rax,QWORD PTR [rbp-0x38]
  49c3ad:	mov    eax,DWORD PTR [rax]
  49c3af:	cdqe
  49c3b1:	shl    rax,0x3
  49c3b5:	mov    rcx,rax
  49c3b8:	shl    rcx,0x4
  49c3bc:	add    rax,rcx
  49c3bf:	lea    rax,[rdx+rax*1]
  49c3c3:	mov    DWORD PTR [rax+0x38],0x0
  49c3ca:	mov    rax,QWORD PTR [rbp-0x28]
  49c3ce:	mov    rdx,QWORD PTR [rax]
  49c3d1:	mov    rax,QWORD PTR [rbp-0x38]
  49c3d5:	mov    eax,DWORD PTR [rax]
  49c3d7:	cdqe
  49c3d9:	shl    rax,0x3
  49c3dd:	mov    rcx,rax
  49c3e0:	shl    rcx,0x4
  49c3e4:	add    rax,rcx
  49c3e7:	lea    rbx,[rdx+rax*1]
  49c3eb:	mov    edi,0x1f5b900
  49c3f0:	call   0x4772f6
  49c3f5:	add    eax,0x5a
  49c3f8:	mov    DWORD PTR [rbx+0x48],eax
  49c3fb:	mov    rax,QWORD PTR [rbp-0x28]
  49c3ff:	mov    rdx,QWORD PTR [rax]
  49c402:	mov    rax,QWORD PTR [rbp-0x38]
  49c406:	mov    eax,DWORD PTR [rax]
  49c408:	cdqe
  49c40a:	shl    rax,0x3
  49c40e:	mov    rcx,rax
  49c411:	shl    rcx,0x4
  49c415:	add    rax,rcx
  49c418:	lea    rax,[rdx+rax*1]
  49c41c:	mov    DWORD PTR [rax+0x4c],0x5
  49c423:	mov    rax,QWORD PTR [rbp-0x28]
  49c427:	mov    rdx,QWORD PTR [rax]
  49c42a:	mov    rax,QWORD PTR [rbp-0x38]
  49c42e:	mov    eax,DWORD PTR [rax]
  49c430:	cdqe
  49c432:	shl    rax,0x3
  49c436:	mov    rcx,rax
  49c439:	shl    rcx,0x4
  49c43d:	add    rax,rcx
  49c440:	lea    rax,[rdx+rax*1]
  49c444:	mov    DWORD PTR [rax+0x50],0x0
  49c44b:	mov    rax,QWORD PTR [rbp-0x28]
  49c44f:	mov    rdx,QWORD PTR [rax]
  49c452:	mov    rax,QWORD PTR [rbp-0x38]
  49c456:	mov    eax,DWORD PTR [rax]
  49c458:	cdqe
  49c45a:	shl    rax,0x3
  49c45e:	mov    rcx,rax
  49c461:	shl    rcx,0x4
  49c465:	add    rax,rcx
  49c468:	lea    rax,[rdx+rax*1]
  49c46c:	mov    QWORD PTR [rax+0x40],0x0
  49c474:	mov    rax,QWORD PTR [rbp-0x28]
  49c478:	mov    rdx,QWORD PTR [rax]
  49c47b:	mov    rax,QWORD PTR [rbp-0x38]
  49c47f:	mov    eax,DWORD PTR [rax]
  49c481:	cdqe
  49c483:	shl    rax,0x3
  49c487:	mov    rcx,rax
  49c48a:	shl    rcx,0x4
  49c48e:	add    rax,rcx
  49c491:	lea    rax,[rdx+rax*1]
  49c495:	mov    DWORD PTR [rax+0x54],0x0
  49c49c:	mov    rax,QWORD PTR [rbp-0x28]
  49c4a0:	mov    rdx,QWORD PTR [rax]
  49c4a3:	mov    rax,QWORD PTR [rbp-0x38]
  49c4a7:	mov    eax,DWORD PTR [rax]
  49c4a9:	cdqe
  49c4ab:	shl    rax,0x3
  49c4af:	mov    rcx,rax
  49c4b2:	shl    rcx,0x4
  49c4b6:	add    rax,rcx
  49c4b9:	lea    rax,[rdx+rax*1]
  49c4bd:	mov    DWORD PTR [rax+0x58],0x0
  49c4c4:	mov    rax,QWORD PTR [rbp-0x28]
  49c4c8:	mov    rdx,QWORD PTR [rax]
  49c4cb:	mov    rax,QWORD PTR [rbp-0x38]
  49c4cf:	mov    eax,DWORD PTR [rax]
  49c4d1:	cdqe
  49c4d3:	shl    rax,0x3
  49c4d7:	mov    rcx,rax
  49c4da:	shl    rcx,0x4
  49c4de:	add    rax,rcx
  49c4e1:	add    rdx,rax
  49c4e4:	mov    rax,QWORD PTR [rbp-0x30]
  49c4e8:	mov    QWORD PTR [rdx],rax
  49c4eb:	mov    rax,QWORD PTR [rbp-0x30]
  49c4ef:	mov    rax,QWORD PTR [rax]
  49c4f2:	add    rax,0x50
  49c4f6:	mov    rax,QWORD PTR [rax]
  49c4f9:	mov    rdx,QWORD PTR [rbp-0x38]
  49c4fd:	mov    edx,DWORD PTR [rdx]
  49c4ff:	movsxd rdx,edx
  49c502:	mov    rcx,rdx
  49c505:	mov    rdx,QWORD PTR [rbp-0x30]
  49c509:	mov    rsi,rcx
  49c50c:	mov    rdi,rdx
  49c50f:	call   rax
  49c511:	mov    rax,QWORD PTR [rbp-0x38]
  49c515:	mov    eax,DWORD PTR [rax]
  49c517:	mov    esi,eax
  49c519:	mov    edi,0x1f65800
  49c51e:	call   0x48637e
  49c523:	mov    rdx,rax
  49c526:	mov    rax,QWORD PTR [rbp-0x38]
  49c52a:	mov    eax,DWORD PTR [rax]
  49c52c:	mov    rcx,rdx
  49c52f:	mov    edx,eax
  49c531:	mov    esi,0x135c738
  49c536:	mov    edi,0x6
  49c53b:	mov    eax,0x0
  49c540:	call   0xf6029c
  49c545:	mov    eax,0x1
  49c54a:	add    rsp,0x38
  49c54e:	pop    rbx
  49c54f:	leave
  49c550:	ret
  49c551:	nop


# ARCHIVE ENTRY: gs-architecture-static-20261003/evidence/network-func-49c552.asm
; EH range 0x49c552..0x49c78c, symbol unnamed
  49c552:	push   rbp
  49c553:	mov    rbp,rsp
  49c556:	push   rbx
  49c557:	sub    rsp,0xc8
  49c55e:	mov    QWORD PTR [rbp-0x88],rdi
  49c565:	mov    DWORD PTR [rbp-0x8c],esi
  49c56b:	mov    edx,DWORD PTR [rbp-0x8c]
  49c571:	mov    rax,QWORD PTR [rbp-0x88]
  49c578:	mov    esi,edx
  49c57a:	mov    rdi,rax
  49c57d:	call   0x45b788
  49c582:	mov    DWORD PTR [rbp-0x34],eax
  49c585:	cmp    DWORD PTR [rbp-0x34],0x0
  49c589:	jle    0x49c766
  49c58f:	mov    BYTE PTR [rbp-0x60],0x0
  49c593:	mov    BYTE PTR [rbp-0x80],0x0
  49c597:	mov    edx,DWORD PTR [rbp-0x8c]
  49c59d:	mov    rax,QWORD PTR [rbp-0x88]
  49c5a4:	mov    esi,edx
  49c5a6:	mov    rdi,rax
  49c5a9:	call   0x49bb9c
  49c5ae:	mov    DWORD PTR [rbp-0x30],eax
  49c5b1:	mov    edx,DWORD PTR [rbp-0x8c]
  49c5b7:	mov    rax,QWORD PTR [rbp-0x88]
  49c5be:	mov    esi,edx
  49c5c0:	mov    rdi,rax
  49c5c3:	call   0x49bbca
  49c5c8:	mov    DWORD PTR [rbp-0x2c],eax
  49c5cb:	cmp    DWORD PTR [rbp-0x30],0x0
  49c5cf:	js     0x49c5e8
  49c5d1:	mov    eax,DWORD PTR [rbp-0x30]
  49c5d4:	cmp    eax,0x4
  49c5d7:	ja     0x49c5e8
  49c5d9:	mov    eax,DWORD PTR [rbp-0x30]
  49c5dc:	cdqe
  49c5de:	mov    rax,QWORD PTR [rax*8+0x1e8f140]
  49c5e6:	jmp    0x49c5ed
  49c5e8:	mov    eax,0x135c766
  49c5ed:	mov    QWORD PTR [rbp-0x28],rax
  49c5f1:	cmp    DWORD PTR [rbp-0x2c],0x0
  49c5f5:	js     0x49c60e
  49c5f7:	mov    eax,DWORD PTR [rbp-0x2c]
  49c5fa:	cmp    eax,0x5
  49c5fd:	ja     0x49c60e
  49c5ff:	mov    eax,DWORD PTR [rbp-0x2c]
  49c602:	cdqe
  49c604:	mov    rax,QWORD PTR [rax*8+0x1e8f180]
  49c60c:	jmp    0x49c613
  49c60e:	mov    eax,0x135c766
  49c613:	mov    QWORD PTR [rbp-0x20],rax
  49c617:	mov    eax,DWORD PTR [rbp-0x34]
  49c61a:	movsxd rcx,eax
  49c61d:	lea    rdx,[rbp-0x80]
  49c621:	mov    rax,QWORD PTR [rbp-0x88]
  49c628:	mov    rax,QWORD PTR [rax+0x10]
  49c62c:	mov    esi,0x0
  49c631:	mov    rdi,rax
  49c634:	call   0x675556
  49c639:	mov    eax,DWORD PTR [rbp-0x34]
  49c63c:	movsxd rcx,eax
  49c63f:	lea    rdx,[rbp-0x60]
  49c643:	mov    rax,QWORD PTR [rbp-0x88]
  49c64a:	mov    rax,QWORD PTR [rax+0x10]
  49c64e:	mov    esi,0x2
  49c653:	mov    rdi,rax
  49c656:	call   0x675556
  49c65b:	mov    rax,QWORD PTR [rbp-0x88]
  49c662:	mov    rdx,QWORD PTR [rax]
  49c665:	mov    eax,DWORD PTR [rbp-0x8c]
  49c66b:	cdqe
  49c66d:	shl    rax,0x3
  49c671:	mov    rcx,rax
  49c674:	shl    rcx,0x4
  49c678:	add    rax,rcx
  49c67b:	lea    rax,[rdx+rax*1]
  49c67f:	add    rax,0x40
  49c683:	mov    rdi,rax
  49c686:	call   0x44b868
  49c68b:	mov    QWORD PTR [rbp-0x18],rax
  49c68f:	cmp    QWORD PTR [rbp-0x18],0x0
  49c694:	je     0x49c724
  49c69a:	mov    rax,QWORD PTR [rbp-0x18]
  49c69e:	mov    edi,DWORD PTR [rax]
  49c6a0:	mov    rax,QWORD PTR [rbp-0x18]
  49c6a4:	mov    esi,DWORD PTR [rax+0x4]
  49c6a7:	mov    rax,QWORD PTR [rbp-0x18]
  49c6ab:	mov    ebx,DWORD PTR [rax+0x8]
  49c6ae:	mov    rax,QWORD PTR [rbp-0x18]
  49c6b2:	mov    ecx,DWORD PTR [rax+0xc]
  49c6b5:	mov    rax,QWORD PTR [rbp-0x18]
  49c6b9:	mov    eax,DWORD PTR [rax+0x10]
  49c6bc:	lea    r11d,[rax+0x1]
  49c6c0:	mov    rax,QWORD PTR [rbp-0x18]
  49c6c4:	mov    eax,DWORD PTR [rax+0x14]
  49c6c7:	lea    r10d,[rax+0x76c]
  49c6ce:	lea    r9,[rbp-0x80]
  49c6d2:	lea    r8,[rbp-0x60]
  49c6d6:	mov    edx,DWORD PTR [rbp-0x34]
  49c6d9:	mov    eax,DWORD PTR [rbp-0x8c]
  49c6df:	mov    DWORD PTR [rsp+0x38],edi
  49c6e3:	mov    DWORD PTR [rsp+0x30],esi
  49c6e7:	mov    DWORD PTR [rsp+0x28],ebx
  49c6eb:	mov    DWORD PTR [rsp+0x20],ecx
  49c6ef:	mov    DWORD PTR [rsp+0x18],r11d
  49c6f4:	mov    DWORD PTR [rsp+0x10],r10d
  49c6f9:	mov    rcx,QWORD PTR [rbp-0x20]
  49c6fd:	mov    QWORD PTR [rsp+0x8],rcx
  49c702:	mov    rcx,QWORD PTR [rbp-0x28]
  49c706:	mov    QWORD PTR [rsp],rcx
  49c70a:	mov    ecx,edx
  49c70c:	mov    edx,eax
  49c70e:	mov    esi,0x135c770
  49c713:	mov    edi,0x6
  49c718:	mov    eax,0x0
  49c71d:	call   0xf6029c
  49c722:	jmp    0x49c782
  49c724:	lea    rsi,[rbp-0x80]
  49c728:	lea    rbx,[rbp-0x60]
  49c72c:	mov    edx,DWORD PTR [rbp-0x34]
  49c72f:	mov    eax,DWORD PTR [rbp-0x8c]
  49c735:	mov    rcx,QWORD PTR [rbp-0x20]
  49c739:	mov    QWORD PTR [rsp+0x8],rcx
  49c73e:	mov    rcx,QWORD PTR [rbp-0x28]
  49c742:	mov    QWORD PTR [rsp],rcx
  49c746:	mov    r9,rsi
  49c749:	mov    r8,rbx
  49c74c:	mov    ecx,edx
  49c74e:	mov    edx,eax
  49c750:	mov    esi,0x135c800
  49c755:	mov    edi,0x6
  49c75a:	mov    eax,0x0
  49c75f:	call   0xf6029c
  49c764:	jmp    0x49c782
  49c766:	mov    eax,DWORD PTR [rbp-0x8c]
  49c76c:	mov    edx,eax
  49c76e:	mov    esi,0x135c870
  49c773:	mov    edi,0x6
  49c778:	mov    eax,0x0
  49c77d:	call   0xf6029c
  49c782:	add    rsp,0xc8
  49c789:	pop    rbx
  49c78a:	leave
  49c78b:	ret


# ARCHIVE ENTRY: gs-architecture-static-20261003/evidence/network-func-49c78c.asm
; EH range 0x49c78c..0x49ca7a, symbol unnamed
  49c78c:	push   rbp
  49c78d:	mov    rbp,rsp
  49c790:	push   rbx
  49c791:	sub    rsp,0xd8
  49c798:	mov    QWORD PTR [rbp-0x98],rdi
  49c79f:	mov    DWORD PTR [rbp-0x9c],esi
  49c7a5:	mov    edx,DWORD PTR [rbp-0x9c]
  49c7ab:	mov    rax,QWORD PTR [rbp-0x98]
  49c7b2:	mov    esi,edx
  49c7b4:	mov    rdi,rax
  49c7b7:	call   0x45b788
  49c7bc:	mov    DWORD PTR [rbp-0x24],eax
  49c7bf:	mov    edx,DWORD PTR [rbp-0x9c]
  49c7c5:	mov    rax,QWORD PTR [rbp-0x98]
  49c7cc:	mov    esi,edx
  49c7ce:	mov    rdi,rax
  49c7d1:	call   0x49bb9c
  49c7d6:	mov    DWORD PTR [rbp-0x20],eax
  49c7d9:	mov    edx,DWORD PTR [rbp-0x9c]
  49c7df:	mov    rax,QWORD PTR [rbp-0x98]
  49c7e6:	mov    esi,edx
  49c7e8:	mov    rdi,rax
  49c7eb:	call   0x49bbca
  49c7f0:	mov    DWORD PTR [rbp-0x1c],eax
  49c7f3:	mov    QWORD PTR [rbp-0x70],0x0
  49c7fb:	mov    QWORD PTR [rbp-0x68],0x0
  49c803:	mov    QWORD PTR [rbp-0x60],0x0
  49c80b:	mov    QWORD PTR [rbp-0x58],0x0
  49c813:	mov    QWORD PTR [rbp-0x90],0x0
  49c81e:	mov    QWORD PTR [rbp-0x88],0x0
  49c829:	mov    QWORD PTR [rbp-0x80],0x0
  49c831:	mov    QWORD PTR [rbp-0x78],0x0
  49c839:	mov    rax,QWORD PTR [rbp-0x98]
  49c840:	mov    rdx,QWORD PTR [rax]
  49c843:	mov    eax,DWORD PTR [rbp-0x9c]
  49c849:	cdqe
  49c84b:	shl    rax,0x3
  49c84f:	mov    rcx,rax
  49c852:	shl    rcx,0x4
  49c856:	add    rax,rcx
  49c859:	lea    rax,[rdx+rax*1]
  49c85d:	mov    QWORD PTR [rbp-0x18],rax
  49c861:	cmp    DWORD PTR [rbp-0x24],0x0
  49c865:	jle    0x49ca6e
  49c86b:	mov    eax,DWORD PTR [rbp-0x24]
  49c86e:	movsxd rcx,eax
  49c871:	lea    rdx,[rbp-0x90]
  49c878:	mov    rax,QWORD PTR [rbp-0x98]
  49c87f:	mov    rax,QWORD PTR [rax+0x10]
  49c883:	mov    esi,0x0
  49c888:	mov    rdi,rax
  49c88b:	call   0x675556
  49c890:	mov    eax,DWORD PTR [rbp-0x24]
  49c893:	movsxd rcx,eax
  49c896:	lea    rdx,[rbp-0x70]
  49c89a:	mov    rax,QWORD PTR [rbp-0x98]
  49c8a1:	mov    rax,QWORD PTR [rax+0x10]
  49c8a5:	mov    esi,0x2
  49c8aa:	mov    rdi,rax
  49c8ad:	call   0x675556
  49c8b2:	mov    DWORD PTR [rbp-0x3c],0x0
  49c8b9:	mov    DWORD PTR [rbp-0x40],0x0
  49c8c0:	mov    DWORD PTR [rbp-0x44],0x0
  49c8c7:	mov    DWORD PTR [rbp-0x48],0x0
  49c8ce:	mov    DWORD PTR [rbp-0x4c],0x0
  49c8d5:	mov    rax,QWORD PTR [rbp-0x18]
  49c8d9:	mov    edx,DWORD PTR [rax+0x70]
  49c8dc:	mov    rax,QWORD PTR [rbp-0x18]
  49c8e0:	mov    eax,DWORD PTR [rax+0x74]
  49c8e3:	add    edx,eax
  49c8e5:	mov    rax,QWORD PTR [rbp-0x18]
  49c8e9:	mov    eax,DWORD PTR [rax+0x6c]
  49c8ec:	mov    ecx,edx
  49c8ee:	sub    ecx,eax
  49c8f0:	mov    eax,ecx
  49c8f2:	mov    DWORD PTR [rbp-0x3c],eax
  49c8f5:	mov    DWORD PTR [rbp-0x38],0xffffffff
  49c8fc:	lea    rdx,[rbp-0x3c]
  49c900:	lea    rax,[rbp-0x38]
  49c904:	mov    rsi,rdx
  49c907:	mov    rdi,rax
  49c90a:	call   0x4a2a40
  49c90f:	mov    eax,DWORD PTR [rax]
  49c911:	mov    DWORD PTR [rbp-0x3c],eax
  49c914:	mov    rax,QWORD PTR [rbp-0x18]
  49c918:	mov    edx,DWORD PTR [rax+0x78]
  49c91b:	mov    rax,QWORD PTR [rbp-0x18]
  49c91f:	mov    eax,DWORD PTR [rax+0x70]
  49c922:	sub    edx,eax
  49c924:	mov    rax,QWORD PTR [rbp-0x18]
  49c928:	mov    eax,DWORD PTR [rax+0x74]
  49c92b:	mov    ecx,edx
  49c92d:	sub    ecx,eax
  49c92f:	mov    eax,ecx
  49c931:	mov    DWORD PTR [rbp-0x40],eax
  49c934:	mov    DWORD PTR [rbp-0x34],0xffffffff
  49c93b:	lea    rdx,[rbp-0x40]
  49c93f:	lea    rax,[rbp-0x34]
  49c943:	mov    rsi,rdx
  49c946:	mov    rdi,rax
  49c949:	call   0x4a2a40
  49c94e:	mov    eax,DWORD PTR [rax]
  49c950:	mov    DWORD PTR [rbp-0x40],eax
  49c953:	mov    rax,QWORD PTR [rbp-0x18]
  49c957:	mov    edx,DWORD PTR [rax+0x7c]
  49c95a:	mov    rax,QWORD PTR [rbp-0x18]
  49c95e:	mov    eax,DWORD PTR [rax+0x78]
  49c961:	mov    ecx,edx
  49c963:	sub    ecx,eax
  49c965:	mov    eax,ecx
  49c967:	mov    DWORD PTR [rbp-0x44],eax
  49c96a:	mov    DWORD PTR [rbp-0x30],0xffffffff
  49c971:	lea    rdx,[rbp-0x44]
  49c975:	lea    rax,[rbp-0x30]
  49c979:	mov    rsi,rdx
  49c97c:	mov    rdi,rax
  49c97f:	call   0x4a2a40
  49c984:	mov    eax,DWORD PTR [rax]
  49c986:	mov    DWORD PTR [rbp-0x44],eax
  49c989:	mov    rax,QWORD PTR [rbp-0x18]
  49c98d:	mov    edx,DWORD PTR [rax+0x80]
  49c993:	mov    rax,QWORD PTR [rbp-0x18]
  49c997:	mov    eax,DWORD PTR [rax+0x7c]
  49c99a:	mov    ecx,edx
  49c99c:	sub    ecx,eax
  49c99e:	mov    eax,ecx
  49c9a0:	mov    DWORD PTR [rbp-0x48],eax
  49c9a3:	mov    DWORD PTR [rbp-0x2c],0xffffffff
  49c9aa:	lea    rdx,[rbp-0x48]
  49c9ae:	lea    rax,[rbp-0x2c]
  49c9b2:	mov    rsi,rdx
  49c9b5:	mov    rdi,rax
  49c9b8:	call   0x4a2a40
  49c9bd:	mov    eax,DWORD PTR [rax]
  49c9bf:	mov    DWORD PTR [rbp-0x48],eax
  49c9c2:	mov    edi,0x1f5b900
  49c9c7:	call   0x4772f6
  49c9cc:	mov    rdx,QWORD PTR [rbp-0x18]
  49c9d0:	mov    edx,DWORD PTR [rdx+0x6c]
  49c9d3:	sub    eax,edx
  49c9d5:	mov    DWORD PTR [rbp-0x4c],eax
  49c9d8:	mov    DWORD PTR [rbp-0x28],0xffffffff
  49c9df:	lea    rdx,[rbp-0x4c]
  49c9e3:	lea    rax,[rbp-0x28]
  49c9e7:	mov    rsi,rdx
  49c9ea:	mov    rdi,rax
  49c9ed:	call   0x4a2a40
  49c9f2:	mov    eax,DWORD PTR [rax]
  49c9f4:	mov    DWORD PTR [rbp-0x4c],eax
  49c9f7:	mov    r8d,DWORD PTR [rbp-0x4c]
  49c9fb:	mov    edi,DWORD PTR [rbp-0x48]
  49c9fe:	mov    esi,DWORD PTR [rbp-0x44]
  49ca01:	mov    ebx,DWORD PTR [rbp-0x40]
  49ca04:	mov    ecx,DWORD PTR [rbp-0x3c]
  49ca07:	mov    rax,QWORD PTR [rbp-0x18]
  49ca0b:	mov    eax,DWORD PTR [rax+0x70]
  49ca0e:	test   eax,eax
  49ca10:	jne    0x49ca19
  49ca12:	mov    eax,0x1
  49ca17:	jmp    0x49ca1e
  49ca19:	mov    eax,0x2
  49ca1e:	lea    r9,[rbp-0x90]
  49ca25:	lea    r10,[rbp-0x70]
  49ca29:	mov    edx,DWORD PTR [rbp-0x9c]
  49ca2f:	mov    DWORD PTR [rsp+0x30],r8d
  49ca34:	mov    DWORD PTR [rsp+0x28],edi
  49ca38:	mov    DWORD PTR [rsp+0x20],esi
  49ca3c:	mov    DWORD PTR [rsp+0x18],ebx
  49ca40:	mov    DWORD PTR [rsp+0x10],ecx
  49ca44:	mov    ecx,DWORD PTR [rbp-0x1c]
  49ca47:	mov    DWORD PTR [rsp+0x8],ecx
  49ca4b:	mov    ecx,DWORD PTR [rbp-0x20]
  49ca4e:	mov    DWORD PTR [rsp],ecx
  49ca51:	mov    r8,r10
  49ca54:	mov    ecx,edx
  49ca56:	mov    edx,eax
  49ca58:	mov    esi,0x135c8a8
  49ca5d:	mov    edi,0x6
  49ca62:	mov    eax,0x0
  49ca67:	call   0xf6029c
  49ca6c:	jmp    0x49ca6f
  49ca6e:	nop
  49ca6f:	add    rsp,0xd8
  49ca76:	pop    rbx
  49ca77:	leave
  49ca78:	ret
  49ca79:	nop


# ARCHIVE ENTRY: gs-architecture-static-20261003/evidence/network-func-4bb42e.asm
; EH range 0x4bb42e..0x4bb46c, symbol unnamed
  4bb42e:	push   rbp
  4bb42f:	mov    rbp,rsp
  4bb432:	mov    QWORD PTR [rbp-0x8],rdi
  4bb436:	mov    DWORD PTR [rbp-0xc],esi
  4bb439:	cmp    DWORD PTR [rbp-0xc],0x0
  4bb43d:	js     0x4bb464
  4bb43f:	mov    rax,QWORD PTR [rbp-0x8]
  4bb443:	mov    eax,DWORD PTR [rax+0x8]
  4bb446:	cmp    eax,DWORD PTR [rbp-0xc]
  4bb449:	jle    0x4bb464
  4bb44b:	mov    rax,QWORD PTR [rbp-0x8]
  4bb44f:	mov    rax,QWORD PTR [rax]
  4bb452:	mov    edx,DWORD PTR [rbp-0xc]
  4bb455:	movsxd rdx,edx
  4bb458:	shl    rdx,0x3
  4bb45c:	add    rax,rdx
  4bb45f:	mov    rax,QWORD PTR [rax]
  4bb462:	jmp    0x4bb469
  4bb464:	mov    eax,0x0
  4bb469:	leave
  4bb46a:	ret
  4bb46b:	nop


# ARCHIVE ENTRY: gs-architecture-static-20261003/evidence/network-func-4d4f3c.asm
; EH range 0x4d4f3c..0x4d4f7a, symbol unnamed
  4d4f3c:	push   rbp
  4d4f3d:	mov    rbp,rsp
  4d4f40:	mov    QWORD PTR [rbp-0x8],rdi
  4d4f44:	mov    DWORD PTR [rbp-0xc],esi
  4d4f47:	cmp    DWORD PTR [rbp-0xc],0x0
  4d4f4b:	js     0x4d4f72
  4d4f4d:	mov    rax,QWORD PTR [rbp-0x8]
  4d4f51:	mov    eax,DWORD PTR [rax+0x8]
  4d4f54:	cmp    eax,DWORD PTR [rbp-0xc]
  4d4f57:	jle    0x4d4f72
  4d4f59:	mov    rax,QWORD PTR [rbp-0x8]
  4d4f5d:	mov    rax,QWORD PTR [rax]
  4d4f60:	mov    edx,DWORD PTR [rbp-0xc]
  4d4f63:	movsxd rdx,edx
  4d4f66:	shl    rdx,0x3
  4d4f6a:	add    rax,rdx
  4d4f6d:	mov    rax,QWORD PTR [rax]
  4d4f70:	jmp    0x4d4f77
  4d4f72:	mov    eax,0x0
  4d4f77:	leave
  4d4f78:	ret
  4d4f79:	nop


# ARCHIVE ENTRY: gs-architecture-static-20261003/evidence/network-func-5ab1b0.asm
; EH range 0x5ab1b0..0x5aca52, symbol unnamed
  5ab1b0:	push   rbp
  5ab1b1:	mov    rbp,rsp
  5ab1b4:	push   r13
  5ab1b6:	push   r12
  5ab1b8:	push   rbx
  5ab1b9:	sub    rsp,0x1a8
  5ab1c0:	mov    QWORD PTR [rbp-0x188],rdi
  5ab1c7:	mov    DWORD PTR [rbp-0x18c],esi
  5ab1cd:	mov    QWORD PTR [rbp-0x198],rdx
  5ab1d4:	mov    QWORD PTR [rbp-0x1a0],rcx
  5ab1db:	mov    QWORD PTR [rbp-0x1a8],r8
  5ab1e2:	mov    DWORD PTR [rbp-0x1ac],r9d
  5ab1e9:	mov    rax,QWORD PTR [rbp-0x188]
  5ab1f0:	mov    eax,DWORD PTR [rax+0x1448]
  5ab1f6:	and    eax,0x4000000
  5ab1fb:	test   eax,eax
  5ab1fd:	je     0x5ab209
  5ab1ff:	mov    eax,0x0
  5ab204:	jmp    0x5aca44
  5ab209:	mov    rax,QWORD PTR [rbp-0x188]
  5ab210:	mov    esi,0x14
  5ab215:	mov    rdi,rax
  5ab218:	call   0x4d4906
  5ab21d:	test   eax,eax
  5ab21f:	setne  al
  5ab222:	test   al,al
  5ab224:	je     0x5ab230
  5ab226:	mov    eax,0x0
  5ab22b:	jmp    0x5aca44
  5ab230:	mov    rax,QWORD PTR [rbp-0x188]
  5ab237:	mov    eax,DWORD PTR [rax+0x140]
  5ab23d:	cmp    eax,0x5
  5ab240:	je     0x5ab254
  5ab242:	mov    rax,QWORD PTR [rbp-0x188]
  5ab249:	mov    eax,DWORD PTR [rax+0x140]
  5ab24f:	cmp    eax,0x6
  5ab252:	jne    0x5ab270
  5ab254:	cmp    DWORD PTR [rbp-0x18c],0xd
  5ab25b:	jne    0x5ab266
  5ab25d:	cmp    DWORD PTR [rbp-0x1ac],0x0
  5ab264:	jne    0x5ab270
  5ab266:	mov    eax,0x0
  5ab26b:	jmp    0x5aca44
  5ab270:	mov    rax,QWORD PTR [rip+0x18e2cf1]        # 0x1e8df68 ; reloc g_SubWorldSet @ 0x210e300
  5ab277:	mov    rdi,rax
  5ab27a:	call   0x4d4a8a
  5ab27f:	mov    edx,eax
  5ab281:	mov    rax,QWORD PTR [rbp-0x188]
  5ab288:	mov    DWORD PTR [rax+0x18e4],edx
  5ab28e:	mov    rax,QWORD PTR [rbp-0x188]
  5ab295:	mov    rdi,rax
  5ab298:	call   0x5cdf62
  5ab29d:	mov    QWORD PTR [rbp-0xf0],0x0
  5ab2a8:	mov    rax,QWORD PTR [rbp-0x188]
  5ab2af:	mov    rdi,rax
  5ab2b2:	call   0x4b9f08
  5ab2b7:	test   eax,eax
  5ab2b9:	setg   al
  5ab2bc:	test   al,al
  5ab2be:	je     0x5ab2f0
  5ab2c0:	mov    rax,QWORD PTR [rbp-0x188]
  5ab2c7:	mov    rdi,rax
  5ab2ca:	call   0x4b9f08
  5ab2cf:	mov    edx,eax
  5ab2d1:	mov    rax,QWORD PTR [rip+0x18e31f0]        # 0x1e8e4c8 ; reloc g_GlobalVariable @ 0x1f67ea0
  5ab2d8:	mov    rax,QWORD PTR [rax+0x12a9e0]
  5ab2df:	mov    esi,edx
  5ab2e1:	mov    rdi,rax
  5ab2e4:	call   0x4d4f3c
  5ab2e9:	mov    QWORD PTR [rbp-0xf0],rax
  5ab2f0:	mov    DWORD PTR [rbp-0xe8],0x0
  5ab2fa:	mov    rax,QWORD PTR [rbp-0x198]
  5ab301:	mov    DWORD PTR [rbp-0xe4],eax
  5ab307:	mov    rax,QWORD PTR [rbp-0x1a0]
  5ab30e:	mov    DWORD PTR [rbp-0xe0],eax
  5ab314:	mov    rax,QWORD PTR [rbp-0x1a8]
  5ab31b:	mov    DWORD PTR [rbp-0xdc],eax
  5ab321:	mov    eax,DWORD PTR [rbp-0x18c]
  5ab327:	cmp    eax,0x14
  5ab32a:	ja     0x5ac9ee
  5ab330:	mov    eax,eax
  5ab332:	lea    rdx,[rax*4+0x0]
  5ab33a:	lea    rax,[rip+0xddc2cb]        # 0x138760c
  5ab341:	mov    eax,DWORD PTR [rdx+rax*1]
  5ab344:	movsxd rdx,eax
  5ab347:	lea    rax,[rip+0xddc2be]        # 0x138760c
  5ab34e:	lea    rax,[rdx+rax*1]
  5ab352:	jmp    rax
  5ab354:	mov    rax,QWORD PTR [rbp-0x188]
  5ab35b:	mov    esi,0xd
  5ab360:	mov    rdi,rax
  5ab363:	call   0x4d4906
  5ab368:	test   eax,eax
  5ab36a:	jne    0x5ab400
  5ab370:	mov    rax,QWORD PTR [rbp-0x188]
  5ab377:	mov    esi,0x11
  5ab37c:	mov    rdi,rax
  5ab37f:	call   0x4d4906
  5ab384:	test   eax,eax
  5ab386:	jne    0x5ab400
  5ab388:	mov    rax,QWORD PTR [rbp-0x188]
  5ab38f:	mov    esi,0x1
  5ab394:	mov    rdi,rax
  5ab397:	call   0x4d4906
  5ab39c:	test   eax,eax
  5ab39e:	jne    0x5ab400
  5ab3a0:	mov    rax,QWORD PTR [rbp-0x188]
  5ab3a7:	mov    esi,0x14
  5ab3ac:	mov    rdi,rax
  5ab3af:	call   0x4d4906
  5ab3b4:	test   eax,eax
  5ab3b6:	jne    0x5ab400
  5ab3b8:	mov    rax,QWORD PTR [rbp-0x188]
  5ab3bf:	mov    esi,0x1b
  5ab3c4:	mov    rdi,rax
  5ab3c7:	call   0x4d4906
  5ab3cc:	test   eax,eax
  5ab3ce:	je     0x5ab3e8
  5ab3d0:	mov    rax,QWORD PTR [rbp-0x188]
  5ab3d7:	mov    esi,0x1
  5ab3dc:	mov    rdi,rax
  5ab3df:	call   0x5cf304
  5ab3e4:	test   eax,eax
  5ab3e6:	jne    0x5ab400
  5ab3e8:	mov    rax,QWORD PTR [rbp-0x188]
  5ab3ef:	mov    esi,0x1c
  5ab3f4:	mov    rdi,rax
  5ab3f7:	call   0x4d4906
  5ab3fc:	test   eax,eax
  5ab3fe:	je     0x5ab407
  5ab400:	mov    eax,0x1
  5ab405:	jmp    0x5ab40c
  5ab407:	mov    eax,0x0
  5ab40c:	test   al,al
  5ab40e:	je     0x5ac9a8
  5ab414:	mov    rax,QWORD PTR [rbp-0x188]
  5ab41b:	mov    rdi,rax
  5ab41e:	call   0x5b6276
  5ab423:	mov    DWORD PTR [rbp-0xe8],0x1
  5ab42d:	jmp    0x5ac9ee
  5ab432:	mov    rax,QWORD PTR [rbp-0x188]
  5ab439:	mov    esi,0x7
  5ab43e:	mov    rdi,rax
  5ab441:	call   0x4d4906
  5ab446:	test   eax,eax
  5ab448:	jne    0x5ab5f1
  5ab44e:	mov    rax,QWORD PTR [rbp-0x188]
  5ab455:	mov    esi,0x8
  5ab45a:	mov    rdi,rax
  5ab45d:	call   0x4d4906
  5ab462:	test   eax,eax
  5ab464:	jne    0x5ab5f1
  5ab46a:	mov    rax,QWORD PTR [rbp-0x188]
  5ab471:	mov    esi,0xd
  5ab476:	mov    rdi,rax
  5ab479:	call   0x4d4906
  5ab47e:	test   eax,eax
  5ab480:	jne    0x5ab5f1
  5ab486:	mov    rax,QWORD PTR [rbp-0x188]
  5ab48d:	mov    esi,0x11
  5ab492:	mov    rdi,rax
  5ab495:	call   0x4d4906
  5ab49a:	test   eax,eax
  5ab49c:	jne    0x5ab5f1
  5ab4a2:	mov    rax,QWORD PTR [rbp-0x188]
  5ab4a9:	mov    esi,0xf
  5ab4ae:	mov    rdi,rax
  5ab4b1:	call   0x4d4906
  5ab4b6:	test   eax,eax
  5ab4b8:	jne    0x5ab5f1
  5ab4be:	mov    rax,QWORD PTR [rbp-0x188]
  5ab4c5:	mov    esi,0xe
  5ab4ca:	mov    rdi,rax
  5ab4cd:	call   0x4d4906
  5ab4d2:	test   eax,eax
  5ab4d4:	jne    0x5ab5f1
  5ab4da:	mov    rax,QWORD PTR [rbp-0x188]
  5ab4e1:	mov    esi,0x10
  5ab4e6:	mov    rdi,rax
  5ab4e9:	call   0x4d4906
  5ab4ee:	test   eax,eax
  5ab4f0:	jne    0x5ab5f1
  5ab4f6:	mov    rax,QWORD PTR [rbp-0x188]
  5ab4fd:	mov    esi,0x2
  5ab502:	mov    rdi,rax
  5ab505:	call   0x4d4906
  5ab50a:	test   eax,eax
  5ab50c:	jne    0x5ab5f1
  5ab512:	mov    rax,QWORD PTR [rbp-0x188]
  5ab519:	mov    esi,0x9
  5ab51e:	mov    rdi,rax
  5ab521:	call   0x4d4906
  5ab526:	test   eax,eax
  5ab528:	jne    0x5ab5f1
  5ab52e:	mov    rax,QWORD PTR [rbp-0x188]
  5ab535:	mov    esi,0xa
  5ab53a:	mov    rdi,rax
  5ab53d:	call   0x4d4906
  5ab542:	test   eax,eax
  5ab544:	jne    0x5ab5f1
  5ab54a:	mov    rax,QWORD PTR [rbp-0x188]
  5ab551:	mov    esi,0xb
  5ab556:	mov    rdi,rax
  5ab559:	call   0x4d4906
  5ab55e:	test   eax,eax
  5ab560:	jne    0x5ab5f1
  5ab566:	mov    rax,QWORD PTR [rbp-0x188]
  5ab56d:	mov    esi,0x5
  5ab572:	mov    rdi,rax
  5ab575:	call   0x4d4906
  5ab57a:	test   eax,eax
  5ab57c:	jne    0x5ab5f1
  5ab57e:	mov    rax,QWORD PTR [rbp-0x188]
  5ab585:	mov    esi,0x15
  5ab58a:	mov    rdi,rax
  5ab58d:	call   0x4d4906
  5ab592:	test   eax,eax
  5ab594:	jne    0x5ab5f1
  5ab596:	mov    rax,QWORD PTR [rbp-0x188]
  5ab59d:	mov    esi,0x1b
  5ab5a2:	mov    rdi,rax
  5ab5a5:	call   0x4d4906
  5ab5aa:	test   eax,eax
  5ab5ac:	jne    0x5ab5f1
  5ab5ae:	mov    rax,QWORD PTR [rbp-0x188]
  5ab5b5:	add    rax,0x1c0
  5ab5bb:	mov    esi,0xc2
  5ab5c0:	mov    rdi,rax
  5ab5c3:	call   0x4d483a
  5ab5c8:	and    eax,0x1
  5ab5cb:	test   al,al
  5ab5cd:	jne    0x5ab5f1
  5ab5cf:	mov    rax,QWORD PTR [rbp-0x188]
  5ab5d6:	add    rax,0x1c0
  5ab5dc:	mov    esi,0xa8
  5ab5e1:	mov    rdi,rax
  5ab5e4:	call   0x4d483a
  5ab5e9:	sar    eax,0x6
  5ab5ec:	cmp    eax,0x2
  5ab5ef:	jne    0x5ab5f8
  5ab5f1:	mov    eax,0x1
  5ab5f6:	jmp    0x5ab5fd
  5ab5f8:	mov    eax,0x0
  5ab5fd:	test   al,al
  5ab5ff:	je     0x5ab60c
  5ab601:	mov    eax,DWORD PTR [rbp-0xe8]
  5ab607:	jmp    0x5aca44
  5ab60c:	mov    rax,QWORD PTR [rbp-0x188]
  5ab613:	add    rax,0xb90
  5ab619:	mov    rdi,rax
  5ab61c:	call   0x5d7ec4
  5ab621:	mov    QWORD PTR [rbp-0x130],rax
  5ab628:	mov    DWORD PTR [rbp-0x114],0x13
  5ab632:	mov    rax,QWORD PTR [rbp-0x188]
  5ab639:	lea    rdx,[rax+0xb90]
  5ab640:	lea    rax,[rbp-0x114]
  5ab647:	mov    rsi,rax
  5ab64a:	mov    rdi,rdx
  5ab64d:	call   0x5d7e9e
  5ab652:	mov    QWORD PTR [rbp-0x120],rax
  5ab659:	lea    rdx,[rbp-0x130]
  5ab660:	lea    rax,[rbp-0x120]
  5ab667:	mov    rsi,rdx
  5ab66a:	mov    rdi,rax
  5ab66d:	call   0x5d7ede
  5ab672:	test   al,al
  5ab674:	jne    0x5ab700
  5ab67a:	mov    rax,QWORD PTR [rbp-0x188]
  5ab681:	add    rax,0xbc0
  5ab687:	mov    rdi,rax
  5ab68a:	call   0x5d7f00
  5ab68f:	xor    eax,0x1
  5ab692:	test   al,al
  5ab694:	je     0x5ab707
  5ab696:	mov    rax,QWORD PTR [rbp-0x188]
  5ab69d:	add    rax,0xbc0
  5ab6a3:	mov    rdi,rax
  5ab6a6:	call   0x5d7ec4
  5ab6ab:	mov    QWORD PTR [rbp-0x110],rax
  5ab6b2:	mov    DWORD PTR [rbp-0xf4],0x13
  5ab6bc:	mov    rax,QWORD PTR [rbp-0x188]
  5ab6c3:	lea    rdx,[rax+0xbc0]
  5ab6ca:	lea    rax,[rbp-0xf4]
  5ab6d1:	mov    rsi,rax
  5ab6d4:	mov    rdi,rdx
  5ab6d7:	call   0x5d7e9e
  5ab6dc:	mov    QWORD PTR [rbp-0x100],rax
  5ab6e3:	lea    rdx,[rbp-0x110]
  5ab6ea:	lea    rax,[rbp-0x100]
  5ab6f1:	mov    rsi,rdx
  5ab6f4:	mov    rdi,rax
  5ab6f7:	call   0x5d7f1a
  5ab6fc:	test   al,al
  5ab6fe:	je     0x5ab707
  5ab700:	mov    eax,0x1
  5ab705:	jmp    0x5ab70c
  5ab707:	mov    eax,0x0
  5ab70c:	test   al,al
  5ab70e:	je     0x5ab71a
  5ab710:	mov    eax,0x0
  5ab715:	jmp    0x5aca44
  5ab71a:	mov    rax,QWORD PTR [rbp-0x188]
  5ab721:	mov    esi,0x2
  5ab726:	mov    rdi,rax
  5ab729:	call   0x4d48e2
  5ab72e:	test   eax,eax
  5ab730:	setne  al
  5ab733:	test   al,al
  5ab735:	je     0x5ab742
  5ab737:	mov    eax,DWORD PTR [rbp-0xe8]
  5ab73d:	jmp    0x5aca44
  5ab742:	mov    rax,QWORD PTR [rbp-0x188]
  5ab749:	mov    edx,0x1
  5ab74e:	mov    esi,0x13
  5ab753:	mov    rdi,rax
  5ab756:	call   0x5bfcb6
  5ab75b:	test   eax,eax
  5ab75d:	sete   al
  5ab760:	test   al,al
  5ab762:	je     0x5ab76f
  5ab764:	mov    eax,DWORD PTR [rbp-0xe8]
  5ab76a:	jmp    0x5aca44
  5ab76f:	mov    rax,QWORD PTR [rbp-0x188]
  5ab776:	mov    rdi,rax
  5ab779:	call   0x5ba4a0
  5ab77e:	mov    DWORD PTR [rbp-0xe8],eax
  5ab784:	jmp    0x5ac9ee
  5ab789:	mov    rax,QWORD PTR [rbp-0x188]
  5ab790:	mov    esi,0x0
  5ab795:	mov    rdi,rax
  5ab798:	call   0x5cef4a
  5ab79d:	test   eax,eax
  5ab79f:	sete   al
  5ab7a2:	test   al,al
  5ab7a4:	je     0x5ab7b0
  5ab7a6:	mov    eax,0x0
  5ab7ab:	jmp    0x5aca44
  5ab7b0:	mov    rax,QWORD PTR [rbp-0x188]
  5ab7b7:	mov    rdi,rax
  5ab7ba:	call   0x5ce984
  5ab7bf:	mov    DWORD PTR [rbp-0xe8],eax
  5ab7c5:	jmp    0x5ac9ee
  5ab7ca:	mov    rax,QWORD PTR [rbp-0x188]
  5ab7d1:	mov    esi,0x100
  5ab7d6:	mov    rdi,rax
  5ab7d9:	call   0x4d48e2
  5ab7de:	test   eax,eax
  5ab7e0:	sete   al
  5ab7e3:	test   al,al
  5ab7e5:	je     0x5ac9ab
  5ab7eb:	mov    rax,QWORD PTR [rbp-0x188]
  5ab7f2:	mov    edx,0x1
  5ab7f7:	mov    esi,0x100
  5ab7fc:	mov    rdi,rax
  5ab7ff:	call   0x5a9398
  5ab804:	mov    rax,QWORD PTR [rbp-0x188]
  5ab80b:	mov    eax,DWORD PTR [rax+0x140]
  5ab811:	cmp    eax,0xd
  5ab814:	je     0x5ab826
  5ab816:	mov    rax,QWORD PTR [rbp-0x188]
  5ab81d:	mov    eax,DWORD PTR [rax+0x140]
  5ab823:	cmp    eax,0x11
  5ab826:	mov    DWORD PTR [rbp-0xe8],0x1
  5ab830:	jmp    0x5ac9ee
  5ab835:	mov    rax,QWORD PTR [rbp-0x188]
  5ab83c:	mov    esi,0x100
  5ab841:	mov    rdi,rax
  5ab844:	call   0x4d48e2
  5ab849:	test   eax,eax
  5ab84b:	setne  al
  5ab84e:	test   al,al
  5ab850:	je     0x5ac9ae
  5ab856:	mov    rax,QWORD PTR [rbp-0x188]
  5ab85d:	mov    edx,0x0
  5ab862:	mov    esi,0x100
  5ab867:	mov    rdi,rax
  5ab86a:	call   0x5a9398
  5ab86f:	mov    rax,QWORD PTR [rbp-0x188]
  5ab876:	mov    eax,DWORD PTR [rax+0x140]
  5ab87c:	cmp    eax,0xd
  5ab87f:	je     0x5ab891
  5ab881:	mov    rax,QWORD PTR [rbp-0x188]
  5ab888:	mov    eax,DWORD PTR [rax+0x140]
  5ab88e:	cmp    eax,0x11
  5ab891:	mov    DWORD PTR [rbp-0xe8],0x1
  5ab89b:	jmp    0x5ac9ee
  5ab8a0:	mov    rax,QWORD PTR [rbp-0x188]
  5ab8a7:	mov    esi,0x1
  5ab8ac:	mov    rdi,rax
  5ab8af:	call   0x5ae882
  5ab8b4:	mov    DWORD PTR [rbp-0xe8],eax
  5ab8ba:	jmp    0x5ac9ee
  5ab8bf:	mov    rax,QWORD PTR [rbp-0x188]
  5ab8c6:	mov    esi,0x0
  5ab8cb:	mov    rdi,rax
  5ab8ce:	call   0x5ae882
  5ab8d3:	mov    DWORD PTR [rbp-0xe8],eax
  5ab8d9:	jmp    0x5ac9ee
  5ab8de:	cmp    DWORD PTR [rbp+0x10],0x0
  5ab8e2:	setne  al
  5ab8e5:	movzx  ebx,al
  5ab8e8:	mov    rdx,QWORD PTR [rbp-0x198]
  5ab8ef:	mov    ecx,DWORD PTR [rbp-0xe0]
  5ab8f5:	mov    rax,QWORD PTR [rbp-0x188]
  5ab8fc:	mov    r8d,ebx
  5ab8ff:	mov    rsi,rax
  5ab902:	mov    rax,QWORD PTR [rip+0x18e10df]        # 0x1e8c9e8 ; reloc g_GlobalFunction @ 0x210aec0
  5ab909:	lea    rdi,[rax+0x2950]
  5ab910:	call   0x6501d0
  5ab915:	jmp    0x5ac9ee
  5ab91a:	mov    rax,QWORD PTR [rbp-0x188]
  5ab921:	mov    eax,DWORD PTR [rax+0x140]
  5ab927:	cmp    eax,0x7
  5ab92a:	je     0x5ab93e
  5ab92c:	mov    rax,QWORD PTR [rbp-0x188]
  5ab933:	mov    eax,DWORD PTR [rax+0x140]
  5ab939:	cmp    eax,0x8
  5ab93c:	jne    0x5ab955
  5ab93e:	mov    rax,QWORD PTR [rbp-0x188]
  5ab945:	movzx  eax,WORD PTR [rax+0x1388]
  5ab94c:	cwde
  5ab94d:	cmp    eax,DWORD PTR [rbp-0xe4]
  5ab953:	je     0x5ab95f
  5ab955:	mov    eax,0x0
  5ab95a:	jmp    0x5aca44
  5ab95f:	mov    rax,QWORD PTR [rbp-0x188]
  5ab966:	mov    rdi,rax
  5ab969:	call   0x5d74f8
  5ab96e:	mov    QWORD PTR [rbp-0xd8],rax
  5ab975:	cmp    QWORD PTR [rbp-0xd8],0x0
  5ab97d:	jne    0x5ab989
  5ab97f:	mov    eax,0x0
  5ab984:	jmp    0x5aca44
  5ab989:	mov    rax,QWORD PTR [rbp-0x188]
  5ab990:	movzx  eax,BYTE PTR [rax+0x138a]
  5ab997:	movsx  edx,al
  5ab99a:	mov    rax,QWORD PTR [rbp-0x188]
  5ab9a1:	movzx  eax,WORD PTR [rax+0x1388]
  5ab9a8:	cwde
  5ab9a9:	mov    rcx,QWORD PTR [rbp-0x188]
  5ab9b0:	lea    rbx,[rcx+0x14d8]
  5ab9b7:	mov    r9d,0x0
  5ab9bd:	mov    r8d,0x0
  5ab9c3:	mov    ecx,0x0
  5ab9c8:	mov    esi,eax
  5ab9ca:	mov    rdi,rbx
  5ab9cd:	call   0x6b421e
  5ab9d2:	mov    rax,QWORD PTR [rbp-0xd8]
  5ab9d9:	mov    rax,QWORD PTR [rax]
  5ab9dc:	add    rax,0x10
  5ab9e0:	mov    rax,QWORD PTR [rax]
  5ab9e3:	mov    rdx,QWORD PTR [rbp-0xd8]
  5ab9ea:	mov    esi,0x4
  5ab9ef:	mov    rdi,rdx
  5ab9f2:	call   rax
  5ab9f4:	mov    DWORD PTR [rbp-0xcc],eax
  5ab9fa:	cmp    DWORD PTR [rbp-0xcc],0xd
  5aba01:	jne    0x5aba41
  5aba03:	mov    rax,QWORD PTR [rbp-0x188]
  5aba0a:	add    rax,0x1c0
  5aba10:	mov    esi,0xc2
  5aba15:	mov    rdi,rax
  5aba18:	call   0x4d483a
  5aba1d:	mov    edx,eax
  5aba1f:	and    edx,0xfffffffe
  5aba22:	mov    rax,QWORD PTR [rbp-0x188]
  5aba29:	add    rax,0x1c0
  5aba2f:	mov    ecx,0x0
  5aba34:	mov    esi,0xc2
  5aba39:	mov    rdi,rax
  5aba3c:	call   0x60abe0
  5aba41:	mov    rax,QWORD PTR [rbp-0x188]
  5aba48:	movzx  eax,BYTE PTR [rax+0x138a]
  5aba4f:	movsx  eax,al
  5aba52:	mov    DWORD PTR [rbp-0xc8],eax
  5aba58:	mov    rax,QWORD PTR [rbp-0x188]
  5aba5f:	movzx  eax,WORD PTR [rax+0x1388]
  5aba66:	cwde
  5aba67:	mov    DWORD PTR [rbp-0xc4],eax
  5aba6d:	mov    rax,QWORD PTR [rbp-0x188]
  5aba74:	movzx  eax,BYTE PTR [rax+0x13a0]
  5aba7b:	cmp    al,0x1
  5aba7d:	jne    0x5abaa9
  5aba7f:	mov    rax,QWORD PTR [rbp-0xd8]
  5aba86:	mov    rax,QWORD PTR [rax]
  5aba89:	add    rax,0x10
  5aba8d:	mov    rax,QWORD PTR [rax]
  5aba90:	mov    rdx,QWORD PTR [rbp-0xd8]
  5aba97:	mov    esi,0x16
  5aba9c:	mov    rdi,rdx
  5aba9f:	call   rax
  5abaa1:	mov    DWORD PTR [rbp-0xc4],eax
  5abaa7:	jmp    0x5abae3
  5abaa9:	mov    rax,QWORD PTR [rbp-0x188]
  5abab0:	movzx  eax,BYTE PTR [rax+0x13a0]
  5abab7:	cmp    al,0x2
  5abab9:	jne    0x5abae3
  5ababb:	mov    rax,QWORD PTR [rbp-0xd8]
  5abac2:	mov    rax,QWORD PTR [rax]
  5abac5:	add    rax,0x10
  5abac9:	mov    rax,QWORD PTR [rax]
  5abacc:	mov    rdx,QWORD PTR [rbp-0xd8]
  5abad3:	mov    esi,0x17
  5abad8:	mov    rdi,rdx
  5abadb:	call   rax
  5abadd:	mov    DWORD PTR [rbp-0xc4],eax
  5abae3:	mov    rax,QWORD PTR [rbp-0x188]
  5abaea:	mov    WORD PTR [rax+0x1388],0x0
  5abaf3:	mov    rax,QWORD PTR [rbp-0x188]
  5abafa:	mov    BYTE PTR [rax+0x138a],0x0
  5abb01:	mov    rax,QWORD PTR [rbp-0x188]
  5abb08:	mov    WORD PTR [rax+0x18b8],0x0
  5abb11:	mov    rax,QWORD PTR [rbp-0x188]
  5abb18:	mov    WORD PTR [rax+0x18b6],0x0
  5abb21:	mov    rax,QWORD PTR [rbp-0x188]
  5abb28:	mov    edx,0x0
  5abb2d:	mov    esi,0x1000
  5abb32:	mov    rdi,rax
  5abb35:	call   0x5a9398
  5abb3a:	mov    rax,QWORD PTR [rbp-0x188]
  5abb41:	mov    edx,0x1
  5abb46:	mov    esi,0x400
  5abb4b:	mov    rdi,rax
  5abb4e:	call   0x5a9398
  5abb53:	mov    rax,QWORD PTR [rbp-0x188]
  5abb5a:	mov    rdi,rax
  5abb5d:	call   0x5b6276
  5abb62:	cmp    QWORD PTR [rbp-0xf0],0x0
  5abb6a:	jne    0x5abb7d
  5abb6c:	mov    rax,QWORD PTR [rbp-0x188]
  5abb73:	mov    rdi,rax
  5abb76:	call   0x5ce6fc
  5abb7b:	jmp    0x5abb84
  5abb7d:	mov    rax,QWORD PTR [rbp-0xf0]
  5abb84:	mov    QWORD PTR [rbp-0xc0],rax
  5abb8b:	cmp    QWORD PTR [rbp-0xc0],0x0
  5abb93:	je     0x5abc4f
  5abb99:	mov    QWORD PTR [rbp-0xb8],0x0
  5abba4:	mov    rax,QWORD PTR [rbp-0x188]
  5abbab:	mov    eax,DWORD PTR [rax+0x1240]
  5abbb1:	test   eax,eax
  5abbb3:	jle    0x5abbe1
  5abbb5:	mov    rax,QWORD PTR [rbp-0x188]
  5abbbc:	mov    edx,DWORD PTR [rax+0x1240]
  5abbc2:	mov    rax,QWORD PTR [rip+0x18e28ff]        # 0x1e8e4c8 ; reloc g_GlobalVariable @ 0x1f67ea0
  5abbc9:	mov    rax,QWORD PTR [rax+0x12a9e8]
  5abbd0:	mov    esi,edx
  5abbd2:	mov    rdi,rax
  5abbd5:	call   0x4bb42e
  5abbda:	mov    QWORD PTR [rbp-0xb8],rax
  5abbe1:	mov    rsi,QWORD PTR [rbp-0xb8]
  5abbe8:	mov    rcx,QWORD PTR [rbp-0x188]
  5abbef:	mov    edx,DWORD PTR [rbp-0xc8]
  5abbf5:	mov    ebx,DWORD PTR [rbp-0xc4]
  5abbfb:	mov    rax,QWORD PTR [rbp-0xc0]
  5abc02:	mov    DWORD PTR [rsp+0x8],0x2
  5abc0a:	mov    DWORD PTR [rsp],0x5
  5abc11:	mov    r9d,0x4
  5abc17:	mov    r8,rsi
  5abc1a:	mov    esi,ebx
  5abc1c:	mov    rdi,rax
  5abc1f:	call   0x4e03b2
  5abc24:	mov    rdx,QWORD PTR [rbp-0xb8]
  5abc2b:	mov    rbx,QWORD PTR [rbp-0x188]
  5abc32:	mov    rax,QWORD PTR [rbp-0xc0]
  5abc39:	mov    r8d,0xc
  5abc3f:	mov    ecx,0x0
  5abc44:	mov    rsi,rbx
  5abc47:	mov    rdi,rax
  5abc4a:	call   0x4e0456
  5abc4f:	mov    DWORD PTR [rbp-0xe8],0x1
  5abc59:	jmp    0x5ac9ee
  5abc5e:	mov    ecx,DWORD PTR [rbp-0xe4]
  5abc64:	mov    rax,QWORD PTR [rbp-0x188]
  5abc6b:	mov    edx,DWORD PTR [rax+0x7c]
  5abc6e:	mov    rax,QWORD PTR [rbp-0x188]
  5abc75:	mov    eax,DWORD PTR [rax+0x74]
  5abc78:	mov    esi,eax
  5abc7a:	mov    rax,QWORD PTR [rip+0x18e0d67]        # 0x1e8c9e8 ; reloc g_GlobalFunction @ 0x210aec0
  5abc81:	lea    rdi,[rax+0x3420]
  5abc88:	call   0x64140a
  5abc8d:	mov    DWORD PTR [rbp-0xa4],eax
  5abc93:	cmp    DWORD PTR [rbp-0xa4],0x0
  5abc9a:	je     0x5ac9b1
  5abca0:	mov    rax,QWORD PTR [rip+0x18e2821]        # 0x1e8e4c8 ; reloc g_GlobalVariable @ 0x1f67ea0
  5abca7:	mov    rax,QWORD PTR [rax+0x12a9e8]
  5abcae:	mov    edx,DWORD PTR [rbp-0xa4]
  5abcb4:	mov    esi,edx
  5abcb6:	mov    rdi,rax
  5abcb9:	call   0x4bb42e
  5abcbe:	mov    QWORD PTR [rbp-0xa0],rax
  5abcc5:	cmp    QWORD PTR [rbp-0xa0],0x0
  5abccd:	je     0x5ac9b4
  5abcd3:	mov    rax,QWORD PTR [rbp-0xa0]
  5abcda:	lea    rcx,[rbp-0x138]
  5abce1:	lea    rdx,[rbp-0x134]
  5abce8:	mov    r8,rcx
  5abceb:	mov    rcx,rdx
  5abcee:	mov    edx,0x4000
  5abcf3:	mov    esi,0x4000
  5abcf8:	mov    rdi,rax
  5abcfb:	call   0x5ffd12
  5abd00:	mov    rax,QWORD PTR [rbp-0x188]
  5abd07:	lea    rcx,[rbp-0x140]
  5abd0e:	lea    rdx,[rbp-0x13c]
  5abd15:	mov    r8,rcx
  5abd18:	mov    rcx,rdx
  5abd1b:	mov    edx,0x4000
  5abd20:	mov    esi,0x4000
  5abd25:	mov    rdi,rax
  5abd28:	call   0x5ffd12
  5abd2d:	mov    ecx,DWORD PTR [rbp-0x138]
  5abd33:	mov    edx,DWORD PTR [rbp-0x134]
  5abd39:	mov    ebx,DWORD PTR [rbp-0x140]
  5abd3f:	mov    eax,DWORD PTR [rbp-0x13c]
  5abd45:	mov    esi,ebx
  5abd47:	mov    edi,eax
  5abd49:	call   0x516d81
  5abd4e:	mov    DWORD PTR [rbp-0xa8],eax
  5abd54:	mov    eax,DWORD PTR [rbp-0xa8]
  5abd5a:	mov    esi,0x40
  5abd5f:	mov    edi,eax
  5abd61:	call   0x516edb
  5abd66:	mov    DWORD PTR [rbp-0xac],eax
  5abd6c:	mov    rax,QWORD PTR [rbp-0x188]
  5abd73:	mov    rdi,rax
  5abd76:	call   0x600596
  5abd7b:	cmp    eax,DWORD PTR [rbp-0xac]
  5abd81:	setne  al
  5abd84:	test   al,al
  5abd86:	je     0x5ac9b7
  5abd8c:	mov    rax,QWORD PTR [rbp-0x188]
  5abd93:	mov    edx,DWORD PTR [rbp-0xac]
  5abd99:	mov    esi,edx
  5abd9b:	mov    rdi,rax
  5abd9e:	call   0x6005ae
  5abda3:	mov    DWORD PTR [rbp-0xe8],0x1
  5abdad:	jmp    0x5ac9ee
  5abdb2:	mov    DWORD PTR [rbp-0xe8],0x0
  5abdbc:	jmp    0x5ac9ee
  5abdc1:	mov    DWORD PTR [rbp-0xe8],0x1
  5abdcb:	jmp    0x5ac9ee
  5abdd0:	mov    DWORD PTR [rbp-0xe8],0x1
  5abdda:	jmp    0x5ac9ee
  5abddf:	mov    DWORD PTR [rbp-0xe8],0x1
  5abde9:	jmp    0x5ac9ee
  5abdee:	mov    rax,QWORD PTR [rbp-0x188]
  5abdf5:	mov    rdi,rax
  5abdf8:	call   0x5b6276
  5abdfd:	jmp    0x5ac9ee
  5abe02:	mov    DWORD PTR [rbp-0xe8],0x1
  5abe0c:	mov    rax,QWORD PTR [rbp-0x188]
  5abe13:	mov    ecx,DWORD PTR [rbp-0xe0]
  5abe19:	mov    edx,DWORD PTR [rbp-0xe4]
  5abe1f:	mov    r9d,0x0
  5abe25:	mov    r8d,0x0
  5abe2b:	mov    rsi,rax
  5abe2e:	mov    rax,QWORD PTR [rip+0x18e0bb3]        # 0x1e8c9e8 ; reloc g_GlobalFunction @ 0x210aec0
  5abe35:	lea    rdi,[rax+0x3420]
  5abe3c:	call   0x6401f0
  5abe41:	jmp    0x5ac9ee
  5abe46:	mov    DWORD PTR [rbp-0xe8],0x1
  5abe50:	mov    rax,QWORD PTR [rbp-0x188]
  5abe57:	mov    esi,0x1
  5abe5c:	mov    rdi,rax
  5abe5f:	call   0x4d48e2
  5abe64:	test   eax,eax
  5abe66:	setne  al
  5abe69:	test   al,al
  5abe6b:	je     0x5abec6
  5abe6d:	mov    DWORD PTR [rbp-0xe8],0x0
  5abe77:	mov    rax,QWORD PTR [rip+0x18e1342]        # 0x1e8d1c0 ; reloc g_strTable @ 0x49043e0
  5abe7e:	lea    rax,[rax+0x1cd00]
  5abe85:	mov    rdi,rax
  5abe88:	call   0x44b3d8
  5abe8d:	mov    r12d,eax
  5abe90:	mov    rax,QWORD PTR [rip+0x18e1329]        # 0x1e8d1c0 ; reloc g_strTable @ 0x49043e0
  5abe97:	lea    rbx,[rax+0x1cd00]
  5abe9e:	mov    rax,QWORD PTR [rbp-0x188]
  5abea5:	mov    rdi,rax
  5abea8:	call   0x4b9f08
  5abead:	mov    ecx,r12d
  5abeb0:	mov    rdx,rbx
  5abeb3:	lea    rsi,[rip+0xddb736]        # 0x13875f0
  5abeba:	mov    edi,eax
  5abebc:	call   0x703d6c
  5abec1:	jmp    0x5ac9ee
  5abec6:	mov    rax,QWORD PTR [rbp-0x188]
  5abecd:	mov    eax,DWORD PTR [rax+0x140]
  5abed3:	test   eax,eax
  5abed5:	je     0x5abf54
  5abed7:	mov    rax,QWORD PTR [rbp-0x188]
  5abede:	mov    eax,DWORD PTR [rax+0x140]
  5abee4:	cmp    eax,0x1
  5abee7:	jne    0x5abefb
  5abee9:	mov    rax,QWORD PTR [rbp-0x188]
  5abef0:	mov    eax,DWORD PTR [rax+0x12f0]
  5abef6:	cmp    eax,0x2
  5abef9:	je     0x5abf54
  5abefb:	mov    DWORD PTR [rbp-0xe8],0x0
  5abf05:	mov    rax,QWORD PTR [rip+0x18e12b4]        # 0x1e8d1c0 ; reloc g_strTable @ 0x49043e0
  5abf0c:	lea    rax,[rax+0x18a00]
  5abf13:	mov    rdi,rax
  5abf16:	call   0x44b3d8
  5abf1b:	mov    r12d,eax
  5abf1e:	mov    rax,QWORD PTR [rip+0x18e129b]        # 0x1e8d1c0 ; reloc g_strTable @ 0x49043e0
  5abf25:	lea    rbx,[rax+0x18a00]
  5abf2c:	mov    rax,QWORD PTR [rbp-0x188]
  5abf33:	mov    rdi,rax
  5abf36:	call   0x4b9f08
  5abf3b:	mov    ecx,r12d
  5abf3e:	mov    rdx,rbx
  5abf41:	lea    rsi,[rip+0xddb6a8]        # 0x13875f0
  5abf48:	mov    edi,eax
  5abf4a:	call   0x703d6c
  5abf4f:	jmp    0x5ac9ee
  5abf54:	cmp    DWORD PTR [rbp-0x1ac],0x0
  5abf5b:	jne    0x5ac012
  5abf61:	mov    DWORD PTR [rbp-0xe8],0x0
  5abf6b:	mov    eax,DWORD PTR [rbp-0xe4]
  5abf71:	imul   eax,eax,0x3e8
  5abf77:	mov    ebx,eax
  5abf79:	add    ebx,DWORD PTR [rbp-0xe0]
  5abf7f:	mov    r12d,DWORD PTR [rbp-0x18c]
  5abf86:	call   0xc8d948
  5abf8b:	mov    rdx,QWORD PTR [rbp-0xf0]
  5abf92:	mov    DWORD PTR [rsp+0x8],ebx
  5abf96:	mov    QWORD PTR [rsp],0x0
  5abf9e:	mov    r9d,0x0
  5abfa4:	mov    r8d,r12d
  5abfa7:	mov    rcx,rdx
  5abfaa:	lea    rdx,[rip+0xddb640]        # 0x13875f1 ; 'npccmd_cheat'
  5abfb1:	mov    esi,0xe
  5abfb6:	mov    rdi,rax
  5abfb9:	call   0xc8da2a
  5abfbe:	cmp    QWORD PTR [rbp-0xf0],0x0
  5abfc6:	je     0x5ac9ba
  5abfcc:	mov    rax,QWORD PTR [rbp-0xf0]
  5abfd3:	mov    eax,DWORD PTR [rax+0x2fc]
  5abfd9:	test   eax,eax
  5abfdb:	js     0x5ac9bd
  5abfe1:	mov    rax,QWORD PTR [rbp-0xf0]
  5abfe8:	mov    eax,DWORD PTR [rax+0x2fc]
  5abfee:	mov    ecx,0x0
  5abff3:	mov    edx,0x20
  5abff8:	mov    esi,eax
  5abffa:	mov    rax,QWORD PTR [rip+0x18e09e7]        # 0x1e8c9e8 ; reloc g_GlobalFunction @ 0x210aec0
  5ac001:	lea    rdi,[rax+0x2950]
  5ac008:	call   0x64f77a
  5ac00d:	jmp    0x5ac9ee
  5ac012:	mov    DWORD PTR [rbp-0x144],0x0
  5ac01c:	mov    DWORD PTR [rbp-0x148],0x0
  5ac026:	mov    rax,QWORD PTR [rbp-0x188]
  5ac02d:	lea    rdx,[rbp-0x148]
  5ac034:	lea    rcx,[rbp-0x144]
  5ac03b:	mov    rsi,rcx
  5ac03e:	mov    rdi,rax
  5ac041:	call   0x5ffc8a
  5ac046:	mov    edx,DWORD PTR [rbp-0x144]
  5ac04c:	mov    rax,QWORD PTR [rbp-0x188]
  5ac053:	mov    DWORD PTR [rax+0x12f4],edx
  5ac059:	mov    edx,DWORD PTR [rbp-0x148]
  5ac05f:	mov    rax,QWORD PTR [rbp-0x188]
  5ac066:	mov    DWORD PTR [rax+0x12f8],edx
  5ac06c:	mov    eax,DWORD PTR [rbp-0xe0]
  5ac072:	shl    eax,0x10
  5ac075:	mov    edx,eax
  5ac077:	add    edx,DWORD PTR [rbp-0xe4]
  5ac07d:	mov    rax,QWORD PTR [rbp-0x188]
  5ac084:	mov    DWORD PTR [rax+0x12fc],edx
  5ac08a:	mov    rax,QWORD PTR [rbp-0x188]
  5ac091:	mov    DWORD PTR [rax+0x1300],0xa0a0000
  5ac09b:	mov    rax,QWORD PTR [rbp-0x188]
  5ac0a2:	mov    rdi,rax
  5ac0a5:	call   0x5b880c
  5ac0aa:	test   eax,eax
  5ac0ac:	setne  al
  5ac0af:	test   al,al
  5ac0b1:	je     0x5ac0d5
  5ac0b3:	mov    rax,QWORD PTR [rbp-0x188]
  5ac0ba:	mov    eax,DWORD PTR [rax+0x18b0]
  5ac0c0:	lea    edx,[rax-0x1]
  5ac0c3:	mov    rax,QWORD PTR [rbp-0x188]
  5ac0ca:	mov    DWORD PTR [rax+0x18b0],edx
  5ac0d0:	jmp    0x5ac9ee
  5ac0d5:	mov    DWORD PTR [rbp-0xe8],0x0
  5ac0df:	mov    rax,QWORD PTR [rbp-0x188]
  5ac0e6:	mov    WORD PTR [rax+0x1388],0x0
  5ac0ef:	mov    rax,QWORD PTR [rbp-0x188]
  5ac0f6:	mov    BYTE PTR [rax+0x138a],0x0
  5ac0fd:	mov    rax,QWORD PTR [rbp-0x188]
  5ac104:	mov    rdi,rax
  5ac107:	call   0x5b6276
  5ac10c:	jmp    0x5ac9ee
  5ac111:	cmp    QWORD PTR [rbp-0xf0],0x0
  5ac119:	je     0x5ac13a
  5ac11b:	mov    rax,QWORD PTR [rbp-0x188]
  5ac122:	mov    esi,0x2
  5ac127:	mov    rdi,rax
  5ac12a:	call   0x4d48e2
  5ac12f:	test   eax,eax
  5ac131:	je     0x5ac13a
  5ac133:	mov    eax,0x1
  5ac138:	jmp    0x5ac13f
  5ac13a:	mov    eax,0x0
  5ac13f:	test   al,al
  5ac141:	je     0x5ac9c0
  5ac147:	mov    rax,QWORD PTR [rbp-0xf0]
  5ac14e:	add    rax,0x3a8
  5ac154:	mov    esi,0xa
  5ac159:	mov    rdi,rax
  5ac15c:	call   0x76997c
  5ac161:	mov    DWORD PTR [rbp-0x94],eax
  5ac167:	cmp    DWORD PTR [rbp-0x94],0x0
  5ac16e:	jle    0x5ac9c3
  5ac174:	mov    rax,QWORD PTR [rip+0x18e234d]        # 0x1e8e4c8 ; reloc g_GlobalVariable @ 0x1f67ea0
  5ac17b:	mov    rax,QWORD PTR [rax+0x12a9f8]
  5ac182:	mov    edx,DWORD PTR [rbp-0x94]
  5ac188:	mov    esi,edx
  5ac18a:	mov    rdi,rax
  5ac18d:	call   0x4f3e80
  5ac192:	mov    QWORD PTR [rbp-0x90],rax
  5ac199:	cmp    QWORD PTR [rbp-0x90],0x0
  5ac1a1:	je     0x5ac9c6
  5ac1a7:	mov    rax,QWORD PTR [rbp-0x188]
  5ac1ae:	mov    edx,0x0
  5ac1b3:	mov    esi,0x2
  5ac1b8:	mov    rdi,rax
  5ac1bb:	call   0x5a9398
  5ac1c0:	mov    rax,QWORD PTR [rbp-0x90]
  5ac1c7:	movzx  eax,WORD PTR [rax+0x96]
  5ac1ce:	test   ax,ax
  5ac1d1:	je     0x5ac1ec
  5ac1d3:	mov    rdx,QWORD PTR [rbp-0x188]
  5ac1da:	mov    rax,QWORD PTR [rbp-0x90]
  5ac1e1:	mov    rsi,rdx
  5ac1e4:	mov    rdi,rax
  5ac1e7:	call   0x74c0bc
  5ac1ec:	mov    rax,QWORD PTR [rbp-0xf0]
  5ac1f3:	add    rax,0x5b20
  5ac1f9:	mov    rdi,rax
  5ac1fc:	call   0x510db4
  5ac201:	mov    rax,QWORD PTR [rbp-0x188]
  5ac208:	add    rax,0x1c0
  5ac20e:	mov    esi,0x100
  5ac213:	mov    rdi,rax
  5ac216:	call   0x60fad4
  5ac21b:	mov    rax,QWORD PTR [rbp-0x90]
  5ac222:	mov    eax,DWORD PTR [rax+0x574]
  5ac228:	test   eax,eax
  5ac22a:	je     0x5ac9c9
  5ac230:	mov    rax,QWORD PTR [rbp-0x90]
  5ac237:	mov    rdi,rax
  5ac23a:	call   0x4b9edc
  5ac23f:	mov    edx,eax
  5ac241:	lea    rax,[rbp-0x160]
  5ac248:	lea    rsi,[rip+0xddb3af]        # 0x13875fe ; '%d'
  5ac24f:	mov    rdi,rax
  5ac252:	mov    eax,0x0
  5ac257:	call   0x44bfb8
  5ac25c:	mov    rax,QWORD PTR [rbp-0x90]
  5ac263:	mov    edx,DWORD PTR [rax+0x574]
  5ac269:	mov    rax,QWORD PTR [rbp-0xf0]
  5ac270:	lea    rcx,[rbp-0x160]
  5ac277:	mov    r9d,0x1
  5ac27d:	mov    r8,rcx
  5ac280:	lea    rcx,[rip+0xddb37a]        # 0x1387601 ; 'OnUnEquip'
  5ac287:	mov    rsi,rax
  5ac28a:	mov    rax,QWORD PTR [rip+0x18e0757]        # 0x1e8c9e8 ; reloc g_GlobalFunction @ 0x210aec0
  5ac291:	mov    rdi,rax
  5ac294:	call   0x4b170c
  5ac299:	jmp    0x5ac9ee
  5ac29e:	mov    DWORD PTR [rbp-0xe8],0x0
  5ac2a8:	mov    eax,DWORD PTR [rbp-0xe4]
  5ac2ae:	mov    DWORD PTR [rbp-0x88],eax
  5ac2b4:	mov    eax,DWORD PTR [rbp-0xe0]
  5ac2ba:	mov    DWORD PTR [rbp-0x84],eax
  5ac2c0:	mov    eax,DWORD PTR [rbp-0x88]
  5ac2c6:	mov    esi,eax
  5ac2c8:	mov    rax,QWORD PTR [rip+0x18e1651]        # 0x1e8d920 ; reloc g_SkillManager @ 0x274d3e0
  5ac2cf:	mov    rdi,rax
  5ac2d2:	call   0x5d7250
  5ac2d7:	cmp    eax,0x19
  5ac2da:	jne    0x5ac339
  5ac2dc:	mov    rax,QWORD PTR [rbp-0x188]
  5ac2e3:	lea    rdx,[rax+0x14d8]
  5ac2ea:	mov    eax,DWORD PTR [rbp-0x88]
  5ac2f0:	mov    esi,eax
  5ac2f2:	mov    rdi,rdx
  5ac2f5:	call   0x56d5ee
  5ac2fa:	test   eax,eax
  5ac2fc:	je     0x5ac339
  5ac2fe:	cmp    DWORD PTR [rbp-0x84],0x0
  5ac305:	jle    0x5ac339
  5ac307:	mov    rax,QWORD PTR [rbp-0x188]
  5ac30e:	lea    rcx,[rax+0x14d8]
  5ac315:	mov    eax,DWORD PTR [rbp-0x88]
  5ac31b:	mov    edx,0x1
  5ac320:	mov    esi,eax
  5ac322:	mov    rdi,rcx
  5ac325:	call   0x4f24e6
  5ac32a:	cmp    eax,DWORD PTR [rbp-0x84]
  5ac330:	jl     0x5ac339
  5ac332:	mov    eax,0x1
  5ac337:	jmp    0x5ac33e
  5ac339:	mov    eax,0x0
  5ac33e:	test   al,al
  5ac340:	je     0x5ac9cc
  5ac346:	mov    edx,DWORD PTR [rbp-0x84]
  5ac34c:	mov    eax,DWORD PTR [rbp-0x88]
  5ac352:	mov    r8d,0xffffffff
  5ac358:	mov    ecx,0x0
  5ac35d:	mov    esi,eax
  5ac35f:	mov    rax,QWORD PTR [rip+0x18e15ba]        # 0x1e8d920 ; reloc g_SkillManager @ 0x274d3e0
  5ac366:	mov    rdi,rax
  5ac369:	call   0x6c0140
  5ac36e:	mov    QWORD PTR [rbp-0x80],rax
  5ac372:	cmp    QWORD PTR [rbp-0x80],0x0
  5ac377:	je     0x5ac9cf
  5ac37d:	mov    rax,QWORD PTR [rbp-0x188]
  5ac384:	mov    ebx,DWORD PTR [rax+0xc]
  5ac387:	mov    edx,DWORD PTR [rbp-0x84]
  5ac38d:	mov    rax,QWORD PTR [rbp-0x80]
  5ac391:	mov    r8d,0x0
  5ac397:	mov    ecx,0x1
  5ac39c:	mov    esi,ebx
  5ac39e:	mov    rdi,rax
  5ac3a1:	call   0x69ea1c
  5ac3a6:	test   eax,eax
  5ac3a8:	setne  al
  5ac3ab:	test   al,al
  5ac3ad:	je     0x5ac9d2
  5ac3b3:	mov    rax,QWORD PTR [rbp-0x188]
  5ac3ba:	mov    ebx,DWORD PTR [rax+0xc]
  5ac3bd:	mov    edx,DWORD PTR [rbp-0x84]
  5ac3c3:	mov    rax,QWORD PTR [rbp-0x80]
  5ac3c7:	mov    r8d,0x0
  5ac3cd:	mov    ecx,0x0
  5ac3d2:	mov    esi,ebx
  5ac3d4:	mov    rdi,rax
  5ac3d7:	call   0x69ea1c
  5ac3dc:	mov    rax,QWORD PTR [rbp-0x188]
  5ac3e3:	mov    eax,DWORD PTR [rax+0x8]
  5ac3e6:	mov    ecx,eax
  5ac3e8:	mov    rax,QWORD PTR [rbp-0x188]
  5ac3ef:	mov    ebx,DWORD PTR [rax+0xc]
  5ac3f2:	mov    edx,DWORD PTR [rbp-0x84]
  5ac3f8:	mov    rax,QWORD PTR [rbp-0x80]
  5ac3fc:	mov    r9d,0x0
  5ac402:	mov    r8d,ecx
  5ac405:	mov    ecx,0xffffffff
  5ac40a:	mov    esi,ebx
  5ac40c:	mov    rdi,rax
  5ac40f:	call   0x6a2804
  5ac414:	jmp    0x5ac9ee
  5ac419:	mov    DWORD PTR [rbp-0xe8],0x0
  5ac423:	mov    eax,DWORD PTR [rbp-0xdc]
  5ac429:	and    eax,0xffff
  5ac42e:	mov    DWORD PTR [rbp-0x78],eax
  5ac431:	mov    eax,DWORD PTR [rbp-0xdc]
  5ac437:	sar    eax,0x10
  5ac43a:	mov    DWORD PTR [rbp-0x74],eax
  5ac43d:	mov    edx,DWORD PTR [rbp-0x74]
  5ac440:	mov    eax,DWORD PTR [rbp-0x78]
  5ac443:	mov    r8d,0xffffffff
  5ac449:	mov    ecx,0x0
  5ac44e:	mov    esi,eax
  5ac450:	mov    rax,QWORD PTR [rip+0x18e14c9]        # 0x1e8d920 ; reloc g_SkillManager @ 0x274d3e0
  5ac457:	mov    rdi,rax
  5ac45a:	call   0x6c0140
  5ac45f:	mov    QWORD PTR [rbp-0x70],rax
  5ac463:	cmp    QWORD PTR [rbp-0x70],0x0
  5ac468:	je     0x5ac9d5
  5ac46e:	mov    rax,QWORD PTR [rbp-0x70]
  5ac472:	mov    rax,QWORD PTR [rax]
  5ac475:	add    rax,0x10
  5ac479:	mov    rax,QWORD PTR [rax]
  5ac47c:	mov    rdx,QWORD PTR [rbp-0x70]
  5ac480:	mov    esi,0x1a
  5ac485:	mov    rdi,rdx
  5ac488:	call   rax
  5ac48a:	and    eax,0x4
  5ac48d:	test   eax,eax
  5ac48f:	sete   al
  5ac492:	test   al,al
  5ac494:	jne    0x5ac9d8
  5ac49a:	mov    eax,DWORD PTR [rbp-0xe4]
  5ac4a0:	mov    DWORD PTR [rbp-0x164],eax
  5ac4a6:	mov    eax,DWORD PTR [rbp-0xe0]
  5ac4ac:	mov    DWORD PTR [rbp-0x168],eax
  5ac4b2:	mov    QWORD PTR [rbp-0x68],0x0
  5ac4ba:	mov    eax,DWORD PTR [rbp-0x164]
  5ac4c0:	cmp    eax,0xffffffff
  5ac4c3:	jne    0x5ac522
  5ac4c5:	mov    eax,DWORD PTR [rbp-0x168]
  5ac4cb:	mov    ecx,eax
  5ac4cd:	mov    rax,QWORD PTR [rbp-0x188]
  5ac4d4:	mov    edx,DWORD PTR [rax+0x7c]
  5ac4d7:	mov    rax,QWORD PTR [rbp-0x188]
  5ac4de:	mov    eax,DWORD PTR [rax+0x74]
  5ac4e1:	mov    esi,eax
  5ac4e3:	mov    rax,QWORD PTR [rip+0x18e04fe]        # 0x1e8c9e8 ; reloc g_GlobalFunction @ 0x210aec0
  5ac4ea:	lea    rdi,[rax+0x3420]
  5ac4f1:	call   0x64140a
  5ac4f6:	mov    DWORD PTR [rbp-0x40],eax
  5ac4f9:	cmp    DWORD PTR [rbp-0x40],0x0
  5ac4fd:	jle    0x5ac9db
  5ac503:	mov    rax,QWORD PTR [rip+0x18e1fbe]        # 0x1e8e4c8 ; reloc g_GlobalVariable @ 0x1f67ea0
  5ac50a:	mov    rax,QWORD PTR [rax+0x12a9e8]
  5ac511:	mov    edx,DWORD PTR [rbp-0x40]
  5ac514:	mov    esi,edx
  5ac516:	mov    rdi,rax
  5ac519:	call   0x4bb42e
  5ac51e:	mov    QWORD PTR [rbp-0x68],rax
  5ac522:	mov    QWORD PTR [rbp-0x60],0x0
  5ac52a:	mov    QWORD PTR [rbp-0x58],0x0
  5ac532:	cmp    QWORD PTR [rbp-0x68],0x0
  5ac537:	je     0x5ac550
  5ac539:	mov    rax,QWORD PTR [rbp-0x68]
  5ac53d:	mov    rdi,rax
  5ac540:	call   0x4b9eee
  5ac545:	test   eax,eax
  5ac547:	je     0x5ac550
  5ac549:	mov    eax,0x1
  5ac54e:	jmp    0x5ac555
  5ac550:	mov    eax,0x0
  5ac555:	test   al,al
  5ac557:	je     0x5ac583
  5ac559:	mov    rax,QWORD PTR [rbp-0x68]
  5ac55d:	mov    rdi,rax
  5ac560:	call   0x4b9f08
  5ac565:	mov    edx,eax
  5ac567:	mov    rax,QWORD PTR [rip+0x18e1f5a]        # 0x1e8e4c8 ; reloc g_GlobalVariable @ 0x1f67ea0
  5ac56e:	mov    rax,QWORD PTR [rax+0x12a9e0]
  5ac575:	mov    esi,edx
  5ac577:	mov    rdi,rax
  5ac57a:	call   0x4d4f3c
  5ac57f:	mov    QWORD PTR [rbp-0x60],rax
  5ac583:	mov    rax,QWORD PTR [rbp-0x188]
  5ac58a:	mov    rdi,rax
  5ac58d:	call   0x4b9eee
  5ac592:	test   eax,eax
  5ac594:	setne  al
  5ac597:	test   al,al
  5ac599:	je     0x5ac5c8
  5ac59b:	mov    rax,QWORD PTR [rbp-0x188]
  5ac5a2:	mov    rdi,rax
  5ac5a5:	call   0x4b9f08
  5ac5aa:	mov    edx,eax
  5ac5ac:	mov    rax,QWORD PTR [rip+0x18e1f15]        # 0x1e8e4c8 ; reloc g_GlobalVariable @ 0x1f67ea0
  5ac5b3:	mov    rax,QWORD PTR [rax+0x12a9e0]
  5ac5ba:	mov    esi,edx
  5ac5bc:	mov    rdi,rax
  5ac5bf:	call   0x4d4f3c
  5ac5c4:	mov    QWORD PTR [rbp-0x58],rax
  5ac5c8:	mov    rax,QWORD PTR [rbp-0x70]
  5ac5cc:	mov    rax,QWORD PTR [rax]
  5ac5cf:	add    rax,0x10
  5ac5d3:	mov    rax,QWORD PTR [rax]
  5ac5d6:	mov    rdx,QWORD PTR [rbp-0x70]
  5ac5da:	mov    esi,0x4
  5ac5df:	mov    rdi,rdx
  5ac5e2:	call   rax
  5ac5e4:	mov    DWORD PTR [rbp-0x4c],eax
  5ac5e7:	cmp    DWORD PTR [rbp-0x4c],0x2
  5ac5eb:	je     0x5ac5f7
  5ac5ed:	cmp    DWORD PTR [rbp-0x4c],0x15
  5ac5f1:	jne    0x5ac9de
  5ac5f7:	mov    rax,QWORD PTR [rip+0x18e1eca]        # 0x1e8e4c8 ; reloc g_GlobalVariable @ 0x1f67ea0
  5ac5fe:	mov    eax,DWORD PTR [rax+0x1c]
  5ac601:	mov    edx,eax
  5ac603:	mov    rax,QWORD PTR [rbp-0x188]
  5ac60a:	lea    rcx,[rax+0x14d8]
  5ac611:	mov    eax,DWORD PTR [rbp-0x78]
  5ac614:	mov    esi,eax
  5ac616:	mov    rdi,rcx
  5ac619:	call   0x6b5432
  5ac61e:	mov    DWORD PTR [rbp-0x3c],eax
  5ac621:	cmp    DWORD PTR [rbp-0x3c],0x0
  5ac625:	jg     0x5ac9e1
  5ac62b:	mov    rax,QWORD PTR [rbp-0x188]
  5ac632:	mov    ebx,DWORD PTR [rax+0xc]
  5ac635:	lea    rsi,[rbp-0x168]
  5ac63c:	lea    rcx,[rbp-0x164]
  5ac643:	mov    edx,DWORD PTR [rbp-0x74]
  5ac646:	mov    rax,QWORD PTR [rbp-0x70]
  5ac64a:	mov    r8,rsi
  5ac64d:	mov    esi,ebx
  5ac64f:	mov    rdi,rax
  5ac652:	call   0x6a0776
  5ac657:	test   eax,eax
  5ac659:	sete   al
  5ac65c:	test   al,al
  5ac65e:	jne    0x5ac9e4
  5ac664:	mov    eax,DWORD PTR [rbp-0x164]
  5ac66a:	cmp    eax,0xffffffff
  5ac66d:	jne    0x5ac6cc
  5ac66f:	mov    eax,DWORD PTR [rbp-0x168]
  5ac675:	mov    ecx,eax
  5ac677:	mov    rax,QWORD PTR [rbp-0x188]
  5ac67e:	mov    edx,DWORD PTR [rax+0x7c]
  5ac681:	mov    rax,QWORD PTR [rbp-0x188]
  5ac688:	mov    eax,DWORD PTR [rax+0x74]
  5ac68b:	mov    esi,eax
  5ac68d:	mov    rax,QWORD PTR [rip+0x18e0354]        # 0x1e8c9e8 ; reloc g_GlobalFunction @ 0x210aec0
  5ac694:	lea    rdi,[rax+0x3420]
  5ac69b:	call   0x64140a
  5ac6a0:	mov    DWORD PTR [rbp-0x38],eax
  5ac6a3:	cmp    DWORD PTR [rbp-0x38],0x0
  5ac6a7:	jle    0x5ac9e7
  5ac6ad:	mov    rax,QWORD PTR [rip+0x18e1e14]        # 0x1e8e4c8 ; reloc g_GlobalVariable @ 0x1f67ea0
  5ac6b4:	mov    rax,QWORD PTR [rax+0x12a9e8]
  5ac6bb:	mov    edx,DWORD PTR [rbp-0x38]
  5ac6be:	mov    esi,edx
  5ac6c0:	mov    rdi,rax
  5ac6c3:	call   0x4bb42e
  5ac6c8:	mov    QWORD PTR [rbp-0x68],rax
  5ac6cc:	mov    rax,QWORD PTR [rbp-0x188]
  5ac6d3:	lea    rbx,[rax+0x14d8]
  5ac6da:	mov    edx,DWORD PTR [rbp-0x74]
  5ac6dd:	mov    eax,DWORD PTR [rbp-0x78]
  5ac6e0:	mov    r9d,0x0
  5ac6e6:	mov    r8d,0x0
  5ac6ec:	mov    ecx,0x0
  5ac6f1:	mov    esi,eax
  5ac6f3:	mov    rdi,rbx
  5ac6f6:	call   0x6b421e
  5ac6fb:	mov    rax,QWORD PTR [rbp-0x188]
  5ac702:	lea    rdx,[rbp-0x170]
  5ac709:	lea    rcx,[rbp-0x16c]
  5ac710:	mov    rsi,rcx
  5ac713:	mov    rdi,rax
  5ac716:	call   0x5ffc8a
  5ac71b:	mov    DWORD PTR [rbp-0x174],0x0
  5ac725:	mov    DWORD PTR [rbp-0x178],0x0
  5ac72f:	mov    eax,DWORD PTR [rbp-0x164]
  5ac735:	cmp    eax,0xffffffff
  5ac738:	jne    0x5ac767
  5ac73a:	cmp    QWORD PTR [rbp-0x68],0x0
  5ac73f:	je     0x5ac9ea
  5ac745:	mov    rax,QWORD PTR [rbp-0x68]
  5ac749:	lea    rdx,[rbp-0x178]
  5ac750:	lea    rcx,[rbp-0x174]
  5ac757:	mov    rsi,rcx
  5ac75a:	mov    rdi,rax
  5ac75d:	call   0x5ffc8a
  5ac762:	jmp    0x5ac834
  5ac767:	mov    eax,DWORD PTR [rbp-0x164]
  5ac76d:	cmp    eax,0xfffffffe
  5ac770:	jne    0x5ac81c
  5ac776:	mov    rax,QWORD PTR [rbp-0x188]
  5ac77d:	mov    eax,DWORD PTR [rax+0x12f8]
  5ac783:	mov    esi,eax
  5ac785:	mov    rax,QWORD PTR [rip+0x18e1874]        # 0x1e8e000 ; reloc g_MissleSet @ 0x26ebb60
  5ac78c:	mov    rdi,rax
  5ac78f:	call   0x5d78a8
  5ac794:	mov    DWORD PTR [rbp-0x34],eax
  5ac797:	mov    QWORD PTR [rbp-0x30],0x0
  5ac79f:	cmp    DWORD PTR [rbp-0x34],0x0
  5ac7a3:	jle    0x5ac7f0
  5ac7a5:	mov    rax,QWORD PTR [rip+0x18deaa4]        # 0x1e8b250 ; reloc g_GlobalValue @ 0x2e595a0
  5ac7ac:	mov    eax,DWORD PTR [rax+0x14]
  5ac7af:	cmp    eax,DWORD PTR [rbp-0x34]
  5ac7b2:	jle    0x5ac7f0
  5ac7b4:	mov    rax,QWORD PTR [rip+0x18e1845]        # 0x1e8e000 ; reloc g_MissleSet @ 0x26ebb60
  5ac7bb:	mov    rdi,rax
  5ac7be:	call   0x5d78d2
  5ac7c3:	mov    rcx,rax
  5ac7c6:	mov    eax,DWORD PTR [rbp-0x34]
  5ac7c9:	movsxd rdx,eax
  5ac7cc:	mov    rax,rdx
  5ac7cf:	shl    rax,0x3
  5ac7d3:	add    rax,rdx
  5ac7d6:	shl    rax,0x5
  5ac7da:	lea    rax,[rcx+rax*1]
  5ac7de:	mov    QWORD PTR [rbp-0x30],rax
  5ac7e2:	cmp    QWORD PTR [rbp-0x30],0x0
  5ac7e7:	je     0x5ac7f0
  5ac7e9:	mov    eax,0x1
  5ac7ee:	jmp    0x5ac7f5
  5ac7f0:	mov    eax,0x0
  5ac7f5:	test   al,al
  5ac7f7:	je     0x5ac9ed
  5ac7fd:	lea    rdx,[rbp-0x178]
  5ac804:	lea    rcx,[rbp-0x174]
  5ac80b:	mov    rax,QWORD PTR [rbp-0x30]
  5ac80f:	mov    rsi,rcx
  5ac812:	mov    rdi,rax
  5ac815:	call   0x5d7ab4
  5ac81a:	jmp    0x5ac834
  5ac81c:	mov    eax,DWORD PTR [rbp-0x164]
  5ac822:	mov    DWORD PTR [rbp-0x174],eax
  5ac828:	mov    eax,DWORD PTR [rbp-0x168]
  5ac82e:	mov    DWORD PTR [rbp-0x178],eax
  5ac834:	mov    edx,DWORD PTR [rbp-0x16c]
  5ac83a:	mov    eax,DWORD PTR [rbp-0x174]
  5ac840:	cmp    edx,eax
  5ac842:	jne    0x5ac854
  5ac844:	mov    edx,DWORD PTR [rbp-0x170]
  5ac84a:	mov    eax,DWORD PTR [rbp-0x178]
  5ac850:	cmp    edx,eax
  5ac852:	je     0x5ac89e
  5ac854:	mov    ecx,DWORD PTR [rbp-0x178]
  5ac85a:	mov    edx,DWORD PTR [rbp-0x174]
  5ac860:	mov    ebx,DWORD PTR [rbp-0x170]
  5ac866:	mov    eax,DWORD PTR [rbp-0x16c]
  5ac86c:	mov    esi,ebx
  5ac86e:	mov    edi,eax
  5ac870:	call   0x516d81
  5ac875:	mov    DWORD PTR [rbp-0x28],eax
  5ac878:	mov    eax,DWORD PTR [rbp-0x28]
  5ac87b:	mov    esi,0x40
  5ac880:	mov    edi,eax
  5ac882:	call   0x516edb
  5ac887:	mov    DWORD PTR [rbp-0x24],eax
  5ac88a:	mov    rax,QWORD PTR [rbp-0x188]
  5ac891:	mov    edx,DWORD PTR [rbp-0x24]
  5ac894:	mov    esi,edx
  5ac896:	mov    rdi,rax
  5ac899:	call   0x6005ae
  5ac89e:	cmp    QWORD PTR [rbp-0x58],0x0
  5ac8a3:	jne    0x5ac8b6
  5ac8a5:	mov    rax,QWORD PTR [rbp-0x188]
  5ac8ac:	mov    rdi,rax
  5ac8af:	call   0x5ce6fc
  5ac8b4:	jmp    0x5ac8ba
  5ac8b6:	mov    rax,QWORD PTR [rbp-0x58]
  5ac8ba:	mov    QWORD PTR [rbp-0x48],rax
  5ac8be:	cmp    QWORD PTR [rbp-0x48],0x0
  5ac8c3:	je     0x5ac8fc
  5ac8c5:	mov    rsi,QWORD PTR [rbp-0x68]
  5ac8c9:	mov    rcx,QWORD PTR [rbp-0x188]
  5ac8d0:	mov    edx,DWORD PTR [rbp-0x74]
  5ac8d3:	mov    ebx,DWORD PTR [rbp-0x78]
  5ac8d6:	mov    rax,QWORD PTR [rbp-0x48]
  5ac8da:	mov    DWORD PTR [rsp+0x8],0xffffffff
  5ac8e2:	mov    DWORD PTR [rsp],0xffffffff
  5ac8e9:	mov    r9d,0x0
  5ac8ef:	mov    r8,rsi
  5ac8f2:	mov    esi,ebx
  5ac8f4:	mov    rdi,rax
  5ac8f7:	call   0x4e03b2
  5ac8fc:	mov    edx,DWORD PTR [rbp-0x74]
  5ac8ff:	mov    ecx,DWORD PTR [rbp-0x78]
  5ac902:	mov    rax,QWORD PTR [rbp-0x188]
  5ac909:	mov    esi,ecx
  5ac90b:	mov    rdi,rax
  5ac90e:	call   0x5c2ecc
  5ac913:	mov    rax,QWORD PTR [rbp-0x188]
  5ac91a:	add    rax,0x1c0
  5ac920:	mov    esi,0x200
  5ac925:	mov    rdi,rax
  5ac928:	call   0x60fad4
  5ac92d:	mov    rax,QWORD PTR [rbp-0x188]
  5ac934:	mov    ecx,DWORD PTR [rbp-0x74]
  5ac937:	mov    edx,DWORD PTR [rbp-0x78]
  5ac93a:	mov    r9d,0x0
  5ac940:	movss  xmm0,DWORD PTR [rip+0xde705c]        # 0x13939a4
  5ac948:	mov    r8d,0xffffffff
  5ac94e:	mov    rsi,rax
  5ac951:	mov    rax,QWORD PTR [rip+0x18e0fc8]        # 0x1e8d920 ; reloc g_SkillManager @ 0x274d3e0
  5ac958:	mov    rdi,rax
  5ac95b:	call   0x6c124a
  5ac960:	mov    r13d,DWORD PTR [rbp-0x168]
  5ac967:	mov    r12d,DWORD PTR [rbp-0x164]
  5ac96e:	mov    rax,QWORD PTR [rbp-0x188]
  5ac975:	mov    rdi,rax
  5ac978:	call   0x4d48bc
  5ac97d:	mov    ebx,eax
  5ac97f:	mov    edx,DWORD PTR [rbp-0x74]
  5ac982:	mov    rax,QWORD PTR [rbp-0x70]
  5ac986:	mov    r9d,0x0
  5ac98c:	mov    r8d,r13d
  5ac98f:	mov    ecx,r12d
  5ac992:	mov    esi,ebx
  5ac994:	mov    rdi,rax
  5ac997:	call   0x6a2804
  5ac99c:	mov    DWORD PTR [rbp-0xe8],0x1
  5ac9a6:	jmp    0x5ac9ee
  5ac9a8:	nop
  5ac9a9:	jmp    0x5ac9ee
  5ac9ab:	nop
  5ac9ac:	jmp    0x5ac9ee
  5ac9ae:	nop
  5ac9af:	jmp    0x5ac9ee
  5ac9b1:	nop
  5ac9b2:	jmp    0x5ac9ee
  5ac9b4:	nop
  5ac9b5:	jmp    0x5ac9ee
  5ac9b7:	nop
  5ac9b8:	jmp    0x5ac9ee
  5ac9ba:	nop
  5ac9bb:	jmp    0x5ac9ee
  5ac9bd:	nop
  5ac9be:	jmp    0x5ac9ee
  5ac9c0:	nop
  5ac9c1:	jmp    0x5ac9ee
  5ac9c3:	nop
  5ac9c4:	jmp    0x5ac9ee
  5ac9c6:	nop
  5ac9c7:	jmp    0x5ac9ee
  5ac9c9:	nop
  5ac9ca:	jmp    0x5ac9ee
  5ac9cc:	nop
  5ac9cd:	jmp    0x5ac9ee
  5ac9cf:	nop
  5ac9d0:	jmp    0x5ac9ee
  5ac9d2:	nop
  5ac9d3:	jmp    0x5ac9ee
  5ac9d5:	nop
  5ac9d6:	jmp    0x5ac9ee
  5ac9d8:	nop
  5ac9d9:	jmp    0x5ac9ee
  5ac9db:	nop
  5ac9dc:	jmp    0x5ac9ee
  5ac9de:	nop
  5ac9df:	jmp    0x5ac9ee
  5ac9e1:	nop
  5ac9e2:	jmp    0x5ac9ee
  5ac9e4:	nop
  5ac9e5:	jmp    0x5ac9ee
  5ac9e7:	nop
  5ac9e8:	jmp    0x5ac9ee
  5ac9ea:	nop
  5ac9eb:	jmp    0x5ac9ee
  5ac9ed:	nop
  5ac9ee:	cmp    DWORD PTR [rbp-0xe8],0x0
  5ac9f5:	je     0x5aca3e
  5ac9f7:	mov    eax,DWORD PTR [rbp-0x18c]
  5ac9fd:	movzx  edx,al
  5aca00:	mov    rax,QWORD PTR [rbp-0x188]
  5aca07:	mov    edi,DWORD PTR [rbp-0xdc]
  5aca0d:	mov    esi,DWORD PTR [rbp-0xe0]
  5aca13:	mov    ecx,DWORD PTR [rbp-0xe4]
  5aca19:	mov    ebx,DWORD PTR [rbp-0x1ac]
  5aca1f:	mov    DWORD PTR [rsp],ebx
  5aca22:	mov    r9d,edi
  5aca25:	mov    r8d,esi
  5aca28:	mov    rsi,rax
  5aca2b:	mov    rax,QWORD PTR [rip+0x18dffb6]        # 0x1e8c9e8 ; reloc g_GlobalFunction @ 0x210aec0
  5aca32:	lea    rdi,[rax+0x2950]
  5aca39:	call   0x6494b0
  5aca3e:	mov    eax,DWORD PTR [rbp-0xe8]
  5aca44:	add    rsp,0x1a8
  5aca4b:	pop    rbx
  5aca4c:	pop    r12
  5aca4e:	pop    r13
  5aca50:	leave
  5aca51:	ret


# ARCHIVE ENTRY: gs-architecture-static-20261003/evidence/network-func-5aca52.asm
; EH range 0x5aca52..0x5acce2, symbol unnamed
  5aca52:	push   rbp
  5aca53:	mov    rbp,rsp
  5aca56:	push   rbx
  5aca57:	sub    rsp,0x58
  5aca5b:	mov    QWORD PTR [rbp-0x38],rdi
  5aca5f:	mov    DWORD PTR [rbp-0x3c],esi
  5aca62:	mov    DWORD PTR [rbp-0x40],edx
  5aca65:	mov    DWORD PTR [rbp-0x44],ecx
  5aca68:	mov    DWORD PTR [rbp-0x48],r8d
  5aca6c:	mov    DWORD PTR [rbp-0x4c],r9d
  5aca70:	mov    edx,DWORD PTR [rbp+0x18]
  5aca73:	mov    eax,DWORD PTR [rbp+0x20]
  5aca76:	mov    BYTE PTR [rbp-0x50],dl
  5aca79:	mov    BYTE PTR [rbp-0x54],al
  5aca7c:	mov    rax,QWORD PTR [rbp-0x38]
  5aca80:	mov    eax,DWORD PTR [rax+0x1448]
  5aca86:	and    eax,0x100000
  5aca8b:	test   eax,eax
  5aca8d:	jne    0x5accd4
  5aca93:	mov    edi,DWORD PTR [rbp-0x4c]
  5aca96:	mov    esi,DWORD PTR [rbp-0x48]
  5aca99:	mov    ecx,DWORD PTR [rbp-0x44]
  5aca9c:	mov    edx,DWORD PTR [rbp-0x40]
  5aca9f:	mov    ebx,DWORD PTR [rbp-0x3c]
  5acaa2:	mov    rax,QWORD PTR [rbp-0x38]
  5acaa6:	mov    r9d,edi
  5acaa9:	mov    r8d,esi
  5acaac:	mov    esi,ebx
  5acaae:	mov    rdi,rax
  5acab1:	call   0x5acce2
  5acab6:	test   eax,eax
  5acab8:	sete   al
  5acabb:	test   al,al
  5acabd:	jne    0x5accd7
  5acac3:	mov    rax,QWORD PTR [rbp-0x38]
  5acac7:	mov    rdi,rax
  5acaca:	call   0x4b9f08
  5acacf:	mov    edx,eax
  5acad1:	mov    rax,QWORD PTR [rip+0x18e19f0]        # 0x1e8e4c8 ; reloc g_GlobalVariable @ 0x1f67ea0
  5acad8:	mov    rax,QWORD PTR [rax+0x12a9e0]
  5acadf:	mov    esi,edx
  5acae1:	mov    rdi,rax
  5acae4:	call   0x4d4f3c
  5acae9:	mov    QWORD PTR [rbp-0x28],rax
  5acaed:	cmp    QWORD PTR [rbp-0x28],0x0
  5acaf2:	je     0x5acb1c
  5acaf4:	mov    rax,QWORD PTR [rbp-0x28]
  5acaf8:	mov    esi,0x40000
  5acafd:	mov    rdi,rax
  5acb00:	call   0x4d49b8
  5acb05:	test   eax,eax
  5acb07:	je     0x5acb1c
  5acb09:	cmp    DWORD PTR [rbp-0x3c],0x8
  5acb0d:	je     0x5acb1c
  5acb0f:	cmp    DWORD PTR [rbp-0x3c],0x9
  5acb13:	je     0x5acb1c
  5acb15:	mov    eax,0x1
  5acb1a:	jmp    0x5acb21
  5acb1c:	mov    eax,0x0
  5acb21:	test   al,al
  5acb23:	jne    0x5accda
  5acb29:	cmp    DWORD PTR [rbp-0x3c],0x2
  5acb2d:	jne    0x5acbc9
  5acb33:	mov    rax,QWORD PTR [rbp-0x38]
  5acb37:	mov    eax,DWORD PTR [rax+0x140]
  5acb3d:	cmp    eax,0x7
  5acb40:	jne    0x5acbc9
  5acb46:	mov    rax,QWORD PTR [rbp-0x38]
  5acb4a:	mov    rdi,rax
  5acb4d:	call   0x5d74f8
  5acb52:	mov    QWORD PTR [rbp-0x18],rax
  5acb56:	cmp    QWORD PTR [rbp-0x18],0x0
  5acb5b:	je     0x5acbb3
  5acb5d:	mov    rax,QWORD PTR [rbp-0x18]
  5acb61:	mov    rax,QWORD PTR [rax]
  5acb64:	add    rax,0x10
  5acb68:	mov    rax,QWORD PTR [rax]
  5acb6b:	mov    rdx,QWORD PTR [rbp-0x18]
  5acb6f:	mov    esi,0x4
  5acb74:	mov    rdi,rdx
  5acb77:	call   rax
  5acb79:	cmp    eax,0x14
  5acb7c:	jne    0x5acbb3
  5acb7e:	mov    rax,QWORD PTR [rbp-0x18]
  5acb82:	mov    rax,QWORD PTR [rax]
  5acb85:	add    rax,0x18
  5acb89:	mov    rax,QWORD PTR [rax]
  5acb8c:	mov    rdx,QWORD PTR [rbp-0x38]
  5acb90:	movzx  edx,BYTE PTR [rdx+0x138a]
  5acb97:	movsx  edx,dl
  5acb9a:	mov    rcx,QWORD PTR [rbp-0x18]
  5acb9e:	mov    esi,0x42
  5acba3:	mov    rdi,rcx
  5acba6:	call   rax
  5acba8:	test   eax,eax
  5acbaa:	jns    0x5acbb3
  5acbac:	mov    eax,0x1
  5acbb1:	jmp    0x5acbb8
  5acbb3:	mov    eax,0x0
  5acbb8:	test   al,al
  5acbba:	je     0x5acbc9
  5acbbc:	mov    rax,QWORD PTR [rbp-0x38]
  5acbc0:	mov    eax,DWORD PTR [rax+0x1300]
  5acbc6:	mov    DWORD PTR [rbp-0x4c],eax
  5acbc9:	cmp    DWORD PTR [rbp-0x3c],0x8
  5acbcd:	je     0x5acbd5
  5acbcf:	cmp    DWORD PTR [rbp-0x3c],0x9
  5acbd3:	jne    0x5acbe7
  5acbd5:	mov    rax,QWORD PTR [rbp-0x38]
  5acbd9:	add    rax,0x144c
  5acbdf:	mov    rdi,rax
  5acbe2:	call   0x5dab2a
  5acbe7:	cmp    DWORD PTR [rbp-0x3c],0x2
  5acbeb:	jne    0x5acc09
  5acbed:	mov    rax,QWORD PTR [rbp-0x38]
  5acbf1:	mov    esi,0x17
  5acbf6:	mov    rdi,rax
  5acbf9:	call   0x4d4906
  5acbfe:	test   eax,eax
  5acc00:	je     0x5acc09
  5acc02:	mov    eax,0x1
  5acc07:	jmp    0x5acc0e
  5acc09:	mov    eax,0x0
  5acc0e:	test   al,al
  5acc10:	je     0x5acc1e
  5acc12:	mov    rax,QWORD PTR [rbp-0x38]
  5acc16:	mov    rdi,rax
  5acc19:	call   0x5bb940
  5acc1e:	mov    rax,QWORD PTR [rbp-0x38]
  5acc22:	add    rax,0x144c
  5acc28:	mov    rdi,rax
  5acc2b:	call   0x5daa0c
  5acc30:	mov    QWORD PTR [rbp-0x20],rax
  5acc34:	cmp    QWORD PTR [rbp-0x20],0x0
  5acc39:	je     0x5accdb
  5acc3f:	mov    rax,QWORD PTR [rbp-0x20]
  5acc43:	mov    edx,DWORD PTR [rbp-0x3c]
  5acc46:	mov    DWORD PTR [rax],edx
  5acc48:	mov    rax,QWORD PTR [rbp-0x20]
  5acc4c:	mov    edx,DWORD PTR [rbp-0x40]
  5acc4f:	mov    DWORD PTR [rax+0x4],edx
  5acc52:	mov    rax,QWORD PTR [rbp-0x20]
  5acc56:	mov    edx,DWORD PTR [rbp-0x44]
  5acc59:	mov    DWORD PTR [rax+0x8],edx
  5acc5c:	mov    rax,QWORD PTR [rbp-0x20]
  5acc60:	mov    edx,DWORD PTR [rbp-0x48]
  5acc63:	mov    DWORD PTR [rax+0xc],edx
  5acc66:	mov    rax,QWORD PTR [rbp-0x20]
  5acc6a:	mov    edx,DWORD PTR [rbp-0x4c]
  5acc6d:	mov    DWORD PTR [rax+0x10],edx
  5acc70:	mov    rax,QWORD PTR [rbp-0x20]
  5acc74:	mov    edx,DWORD PTR [rbp+0x10]
  5acc77:	mov    DWORD PTR [rax+0x14],edx
  5acc7a:	mov    rax,QWORD PTR [rbp-0x38]
  5acc7e:	mov    rdi,rax
  5acc81:	call   0x4b9eee
  5acc86:	test   eax,eax
  5acc88:	setne  al
  5acc8b:	test   al,al
  5acc8d:	je     0x5accab
  5acc8f:	mov    rax,QWORD PTR [rbp-0x38]
  5acc93:	mov    eax,DWORD PTR [rax+0x1448]
  5acc99:	mov    edx,eax
  5acc9b:	and    edx,0xfff7ffff
  5acca1:	mov    rax,QWORD PTR [rbp-0x38]
  5acca5:	mov    DWORD PTR [rax+0x1448],edx
  5accab:	mov    rax,QWORD PTR [rbp-0x38]
  5accaf:	mov    rdi,rax
  5accb2:	call   0x5cdf62
  5accb7:	mov    rax,QWORD PTR [rip+0x18e12aa]        # 0x1e8df68 ; reloc g_SubWorldSet @ 0x210e300
  5accbe:	mov    rdi,rax
  5accc1:	call   0x4d4a8a
  5accc6:	mov    edx,eax
  5accc8:	mov    rax,QWORD PTR [rbp-0x38]
  5acccc:	mov    DWORD PTR [rax+0x18e4],edx
  5accd2:	jmp    0x5accdb
  5accd4:	nop
  5accd5:	jmp    0x5accdb
  5accd7:	nop
  5accd8:	jmp    0x5accdb
  5accda:	nop
  5accdb:	add    rsp,0x58
  5accdf:	pop    rbx
  5acce0:	leave
  5acce1:	ret


# ARCHIVE ENTRY: gs-architecture-static-20261003/evidence/network-func-64863a.asm
; EH range 0x64863a..0x6487b8, symbol unnamed
  64863a:	push   rbp
  64863b:	mov    rbp,rsp
  64863e:	push   r12
  648640:	push   rbx
  648641:	sub    rsp,0x50
  648645:	mov    QWORD PTR [rbp-0x38],rdi
  648649:	mov    QWORD PTR [rbp-0x40],rsi
  64864d:	mov    QWORD PTR [rbp-0x48],rdx
  648651:	mov    QWORD PTR [rbp-0x50],rcx
  648655:	mov    DWORD PTR [rbp-0x54],r8d
  648659:	cmp    QWORD PTR [rbp-0x48],0x0
  64865e:	je     0x6487a5
  648664:	mov    rax,QWORD PTR [rbp-0x48]
  648668:	mov    rax,QWORD PTR [rax]
  64866b:	add    rax,0x8
  64866f:	mov    rax,QWORD PTR [rax]
  648672:	mov    rdx,QWORD PTR [rbp-0x48]
  648676:	mov    rdi,rdx
  648679:	call   rax
  64867b:	test   eax,eax
  64867d:	setne  al
  648680:	test   al,al
  648682:	je     0x648719
  648688:	mov    rax,QWORD PTR [rbp-0x48]
  64868c:	mov    QWORD PTR [rbp-0x28],rax
  648690:	mov    rax,QWORD PTR [rbp-0x28]
  648694:	mov    eax,DWORD PTR [rax+0x2fc]
  64869a:	test   eax,eax
  64869c:	js     0x6486df
  64869e:	mov    rax,QWORD PTR [rbp-0x28]
  6486a2:	mov    rdi,rax
  6486a5:	call   0x4b9eca
  6486aa:	test   eax,eax
  6486ac:	je     0x6486df
  6486ae:	mov    rax,QWORD PTR [rbp-0x28]
  6486b2:	mov    esi,0x10
  6486b7:	mov    rdi,rax
  6486ba:	call   0x4d49b8
  6486bf:	test   eax,eax
  6486c1:	jne    0x6486df
  6486c3:	mov    rax,QWORD PTR [rbp-0x28]
  6486c7:	mov    esi,0x8000
  6486cc:	mov    rdi,rax
  6486cf:	call   0x4d49b8
  6486d4:	test   eax,eax
  6486d6:	jne    0x6486df
  6486d8:	mov    eax,0x1
  6486dd:	jmp    0x6486e4
  6486df:	mov    eax,0x0
  6486e4:	test   al,al
  6486e6:	je     0x6487a8
  6486ec:	mov    r12,QWORD PTR [rbp-0x50]
  6486f0:	mov    rax,QWORD PTR [rbp-0x28]
  6486f4:	mov    rdi,rax
  6486f7:	call   0x4dcef4
  6486fc:	mov    ebx,eax
  6486fe:	mov    edx,DWORD PTR [rbp-0x54]
  648701:	mov    rax,QWORD PTR [rbp-0x40]
  648705:	mov    ecx,edx
  648707:	mov    rdx,r12
  64870a:	mov    esi,ebx
  64870c:	mov    rdi,rax
  64870f:	call   0x663a7a
  648714:	jmp    0x6487af
  648719:	mov    rax,QWORD PTR [rbp-0x48]
  64871d:	mov    rax,QWORD PTR [rax]
  648720:	add    rax,0x18
  648724:	mov    rax,QWORD PTR [rax]
  648727:	mov    rdx,QWORD PTR [rbp-0x48]
  64872b:	mov    rdi,rdx
  64872e:	call   rax
  648730:	test   eax,eax
  648732:	setne  al
  648735:	test   al,al
  648737:	je     0x6487ab
  648739:	mov    rax,QWORD PTR [rbp-0x48]
  64873d:	mov    QWORD PTR [rbp-0x20],rax
  648741:	mov    rax,QWORD PTR [rbp-0x20]
  648745:	mov    eax,DWORD PTR [rax+0x150]
  64874b:	test   eax,eax
  64874d:	js     0x648771
  64874f:	mov    rax,QWORD PTR [rbp-0x20]
  648753:	mov    rdi,rax
  648756:	call   0x4b9eca
  64875b:	test   eax,eax
  64875d:	je     0x648771
  64875f:	mov    rax,QWORD PTR [rbp-0x50]
  648763:	movzx  eax,BYTE PTR [rax]
  648766:	cmp    al,0x26
  648768:	jne    0x648771
  64876a:	mov    eax,0x1
  64876f:	jmp    0x648776
  648771:	mov    eax,0x0
  648776:	test   al,al
  648778:	je     0x6487ae
  64877a:	mov    rax,QWORD PTR [rbp-0x20]
  64877e:	mov    rdi,rax
  648781:	call   0x4d4a20
  648786:	neg    eax
  648788:	mov    DWORD PTR [rbp-0x14],eax
  64878b:	mov    rdx,QWORD PTR [rbp-0x50]
  64878f:	mov    ecx,DWORD PTR [rbp-0x54]
  648792:	mov    ebx,DWORD PTR [rbp-0x14]
  648795:	mov    rax,QWORD PTR [rbp-0x40]
  648799:	mov    esi,ebx
  64879b:	mov    rdi,rax
  64879e:	call   0x663a7a
  6487a3:	jmp    0x6487af
  6487a5:	nop
  6487a6:	jmp    0x6487af
  6487a8:	nop
  6487a9:	jmp    0x6487af
  6487ab:	nop
  6487ac:	jmp    0x6487af
  6487ae:	nop
  6487af:	add    rsp,0x50
  6487b3:	pop    rbx
  6487b4:	pop    r12
  6487b6:	leave
  6487b7:	ret


# ARCHIVE ENTRY: gs-architecture-static-20261003/evidence/network-func-6487b8.asm
; EH range 0x6487b8..0x6488d0, symbol unnamed
  6487b8:	push   rbp
  6487b9:	mov    rbp,rsp
  6487bc:	sub    rsp,0x50
  6487c0:	mov    QWORD PTR [rbp-0x28],rdi
  6487c4:	mov    DWORD PTR [rbp-0x2c],esi
  6487c7:	mov    rax,rcx
  6487ca:	mov    DWORD PTR [rbp-0x44],r8d
  6487ce:	mov    QWORD PTR [rbp-0x40],rdx
  6487d2:	mov    QWORD PTR [rbp-0x38],rax
  6487d6:	cmp    DWORD PTR [rbp-0x2c],0x707
  6487dd:	jbe    0x6487e9
  6487df:	mov    eax,0x0
  6487e4:	jmp    0x6488ce
  6487e9:	mov    rax,QWORD PTR [rip+0x1845cd8]        # 0x1e8e4c8 ; reloc g_GlobalVariable @ 0x1f67ea0
  6487f0:	mov    rax,QWORD PTR [rax+0x12a9e0]
  6487f7:	lea    rdx,[rbp-0x10]
  6487fb:	mov    rsi,rdx
  6487fe:	mov    rdi,rax
  648801:	call   0x659182
  648806:	mov    DWORD PTR [rbp-0x4],eax
  648809:	jmp    0x6488ba
  64880e:	mov    rax,QWORD PTR [rbp-0x10]
  648812:	mov    eax,DWORD PTR [rax+0x2fc]
  648818:	cmp    eax,0xffffffff
  64881b:	jne    0x648898
  64881d:	lea    rax,[rbp-0x20]
  648821:	mov    edx,0x10
  648826:	mov    esi,0x0
  64882b:	mov    rdi,rax
  64882e:	call   0x44b268
  648833:	mov    rax,QWORD PTR [rbp-0x10]
  648837:	lea    rcx,[rax+0x188]
  64883e:	lea    rax,[rbp-0x20]
  648842:	mov    edx,0x10
  648847:	mov    rsi,rax
  64884a:	mov    rdi,rcx
  64884d:	call   0x44c098
  648852:	test   eax,eax
  648854:	je     0x648898
  648856:	mov    rax,QWORD PTR [rbp-0x10]
  64885a:	lea    rcx,[rax+0x188]
  648861:	lea    rax,[rbp-0x40]
  648865:	mov    edx,0x10
  64886a:	mov    rsi,rax
  64886d:	mov    rdi,rcx
  648870:	call   0x44c098
  648875:	test   eax,eax
  648877:	jne    0x648898
  648879:	mov    rax,QWORD PTR [rbp-0x10]
  64887d:	mov    edx,DWORD PTR [rbp-0x2c]
  648880:	mov    DWORD PTR [rax+0x2fc],edx
  648886:	mov    rax,QWORD PTR [rbp-0x10]
  64888a:	mov    edx,DWORD PTR [rbp-0x44]
  64888d:	mov    DWORD PTR [rax+0x304],edx
  648893:	mov    eax,DWORD PTR [rbp-0x4]
  648896:	jmp    0x6488ce
  648898:	mov    rax,QWORD PTR [rip+0x1845c29]        # 0x1e8e4c8 ; reloc g_GlobalVariable @ 0x1f67ea0
  64889f:	mov    rax,QWORD PTR [rax+0x12a9e0]
  6488a6:	lea    rdx,[rbp-0x10]
  6488aa:	mov    ecx,DWORD PTR [rbp-0x4]
  6488ad:	mov    esi,ecx
  6488af:	mov    rdi,rax
  6488b2:	call   0x6591e4
  6488b7:	mov    DWORD PTR [rbp-0x4],eax
  6488ba:	cmp    DWORD PTR [rbp-0x4],0x0
  6488be:	setne  al
  6488c1:	test   al,al
  6488c3:	jne    0x64880e
  6488c9:	mov    eax,0x0
  6488ce:	leave
  6488cf:	ret


# ARCHIVE ENTRY: gs-architecture-static-20261003/evidence/network-func-659df6.asm
; EH range 0x659df6..0x65a068, symbol unnamed
  659df6:	push   rbp
  659df7:	mov    rbp,rsp
  659dfa:	push   rbx
  659dfb:	sub    rsp,0xe8
  659e02:	mov    QWORD PTR [rbp-0xd8],rdi
  659e09:	mov    QWORD PTR [rbp-0xe0],rsi
  659e10:	mov    rax,QWORD PTR [rbp-0xd8]
  659e17:	mov    rdi,rax
  659e1a:	call   0x659be0
  659e1f:	mov    QWORD PTR [rbp-0x28],rax
  659e23:	mov    rax,QWORD PTR [rbp-0xd8]
  659e2a:	mov    rdi,rax
  659e2d:	call   0x659bf2
  659e32:	mov    QWORD PTR [rbp-0x20],rax
  659e36:	mov    BYTE PTR [rbp-0x11],0x1
  659e3a:	jmp    0x659eab
  659e3c:	mov    rax,QWORD PTR [rbp-0x28]
  659e40:	mov    QWORD PTR [rbp-0x20],rax
  659e44:	mov    rax,QWORD PTR [rbp-0x28]
  659e48:	mov    rdi,rax
  659e4b:	call   0x65a130
  659e50:	mov    rbx,rax
  659e53:	mov    rdx,QWORD PTR [rbp-0xe0]
  659e5a:	lea    rax,[rbp-0xc1]
  659e61:	mov    rsi,rdx
  659e64:	mov    rdi,rax
  659e67:	call   0x659cee
  659e6c:	mov    rcx,rax
  659e6f:	mov    rax,QWORD PTR [rbp-0xd8]
  659e76:	mov    rdx,rbx
  659e79:	mov    rsi,rcx
  659e7c:	mov    rdi,rax
  659e7f:	call   0x464aa0
  659e84:	mov    BYTE PTR [rbp-0x11],al
  659e87:	cmp    BYTE PTR [rbp-0x11],0x0
  659e8b:	je     0x659e9b
  659e8d:	mov    rax,QWORD PTR [rbp-0x28]
  659e91:	mov    rdi,rax
  659e94:	call   0x65a15c
  659e99:	jmp    0x659ea7
  659e9b:	mov    rax,QWORD PTR [rbp-0x28]
  659e9f:	mov    rdi,rax
  659ea2:	call   0x65a16e
  659ea7:	mov    QWORD PTR [rbp-0x28],rax
  659eab:	cmp    QWORD PTR [rbp-0x28],0x0
  659eb0:	setne  al
  659eb3:	test   al,al
  659eb5:	jne    0x659e3c
  659eb7:	mov    rdx,QWORD PTR [rbp-0x20]
  659ebb:	lea    rax,[rbp-0xd0]
  659ec2:	mov    rsi,rdx
  659ec5:	mov    rdi,rax
  659ec8:	call   0x659c96
  659ecd:	cmp    BYTE PTR [rbp-0x11],0x0
  659ed1:	je     0x659f82
  659ed7:	mov    rax,QWORD PTR [rbp-0xd8]
  659ede:	mov    rdi,rax
  659ee1:	call   0x65a250
  659ee6:	mov    QWORD PTR [rbp-0xc0],rax
  659eed:	lea    rdx,[rbp-0xc0]
  659ef4:	lea    rax,[rbp-0xd0]
  659efb:	mov    rsi,rdx
  659efe:	mov    rdi,rax
  659f01:	call   0x659450
  659f06:	test   al,al
  659f08:	je     0x659f73
  659f0a:	mov    BYTE PTR [rbp-0x81],0x1
  659f11:	mov    rdx,QWORD PTR [rbp-0x20]
  659f15:	mov    rbx,QWORD PTR [rbp-0x28]
  659f19:	mov    rcx,QWORD PTR [rbp-0xe0]
  659f20:	mov    rax,QWORD PTR [rbp-0xd8]
  659f27:	mov    rsi,rbx
  659f2a:	mov    rdi,rax
  659f2d:	call   0x659d12
  659f32:	mov    QWORD PTR [rbp-0x80],rax
  659f36:	lea    rdx,[rbp-0x81]
  659f3d:	lea    rcx,[rbp-0x80]
  659f41:	lea    rax,[rbp-0xa0]
  659f48:	mov    rsi,rcx
  659f4b:	mov    rdi,rax
  659f4e:	call   0x65a27c
  659f53:	mov    rax,QWORD PTR [rbp-0xa0]
  659f5a:	mov    QWORD PTR [rbp-0xb0],rax
  659f61:	movzx  eax,BYTE PTR [rbp-0x98]
  659f68:	mov    BYTE PTR [rbp-0xa8],al
  659f6e:	jmp    0x65a050
  659f73:	lea    rax,[rbp-0xd0]
  659f7a:	mov    rdi,rax
  659f7d:	call   0x65a2aa
  659f82:	mov    rdx,QWORD PTR [rbp-0xe0]
  659f89:	lea    rax,[rbp-0x71]
  659f8d:	mov    rsi,rdx
  659f90:	mov    rdi,rax
  659f93:	call   0x659cee
  659f98:	mov    rbx,rax
  659f9b:	mov    rax,QWORD PTR [rbp-0xd0]
  659fa2:	mov    rdi,rax
  659fa5:	call   0x659cc2
  659faa:	mov    rcx,rax
  659fad:	mov    rax,QWORD PTR [rbp-0xd8]
  659fb4:	mov    rdx,rbx
  659fb7:	mov    rsi,rcx
  659fba:	mov    rdi,rax
  659fbd:	call   0x464aa0
  659fc2:	test   al,al
  659fc4:	je     0x65a01d
  659fc6:	mov    BYTE PTR [rbp-0x51],0x1
  659fca:	mov    rdx,QWORD PTR [rbp-0x20]
  659fce:	mov    rbx,QWORD PTR [rbp-0x28]
  659fd2:	mov    rcx,QWORD PTR [rbp-0xe0]
  659fd9:	mov    rax,QWORD PTR [rbp-0xd8]
  659fe0:	mov    rsi,rbx
  659fe3:	mov    rdi,rax
  659fe6:	call   0x659d12
  659feb:	mov    QWORD PTR [rbp-0x50],rax
  659fef:	lea    rdx,[rbp-0x51]
  659ff3:	lea    rcx,[rbp-0x50]
  659ff7:	lea    rax,[rbp-0x70]
  659ffb:	mov    rsi,rcx
  659ffe:	mov    rdi,rax
  65a001:	call   0x65a27c
  65a006:	mov    rax,QWORD PTR [rbp-0x70]
  65a00a:	mov    QWORD PTR [rbp-0xb0],rax
  65a011:	movzx  eax,BYTE PTR [rbp-0x68]
  65a015:	mov    BYTE PTR [rbp-0xa8],al
  65a01b:	jmp    0x65a050
  65a01d:	mov    BYTE PTR [rbp-0x29],0x0
  65a021:	lea    rdx,[rbp-0x29]
  65a025:	lea    rcx,[rbp-0xd0]
  65a02c:	lea    rax,[rbp-0x40]
  65a030:	mov    rsi,rcx
  65a033:	mov    rdi,rax
  65a036:	call   0x65a27c
  65a03b:	mov    rax,QWORD PTR [rbp-0x40]
  65a03f:	mov    QWORD PTR [rbp-0xb0],rax
  65a046:	movzx  eax,BYTE PTR [rbp-0x38]
  65a04a:	mov    BYTE PTR [rbp-0xa8],al
  65a050:	mov    rax,QWORD PTR [rbp-0xb0]
  65a057:	mov    edx,DWORD PTR [rbp-0xa8]
  65a05d:	add    rsp,0xe8
  65a064:	pop    rbx
  65a065:	leave
  65a066:	ret
  65a067:	nop


# ARCHIVE ENTRY: gs-architecture-static-20261003/evidence/network-func-65a498.asm
; EH range 0x65a498..0x65a5d0, symbol unnamed
  65a498:	push   rbp
  65a499:	mov    rbp,rsp
  65a49c:	push   r12
  65a49e:	push   rbx
  65a49f:	sub    rsp,0x20
  65a4a3:	mov    QWORD PTR [rbp-0x28],rdi
  65a4a7:	mov    rax,QWORD PTR [rbp-0x28]
  65a4ab:	mov    rdi,rax
  65a4ae:	call   0x66162e
  65a4b3:	mov    rax,QWORD PTR [rbp-0x28]
  65a4b7:	add    rax,0x10
  65a4bb:	mov    rdi,rax
  65a4be:	call   0x66162e
  65a4c3:	mov    rax,QWORD PTR [rbp-0x28]
  65a4c7:	add    rax,0x20
  65a4cb:	mov    rdi,rax
  65a4ce:	call   0x66162e
  65a4d3:	mov    rax,QWORD PTR [rbp-0x28]
  65a4d7:	add    rax,0x30
  65a4db:	mov    rdi,rax
  65a4de:	call   0x6616b4
  65a4e3:	mov    WORD PTR [rbp-0x14],0x3
  65a4e9:	mov    rax,QWORD PTR [rbp-0x28]
  65a4ed:	lea    rdx,[rax+0x30]
  65a4f1:	lea    rax,[rbp-0x14]
  65a4f5:	mov    rsi,rax
  65a4f8:	mov    rdi,rdx
  65a4fb:	call   0x66174c
  65a500:	mov    rdx,QWORD PTR [rip+0x1830149]        # 0x1e8a650 ; reloc KNewProtocolProcess::P_ProcessGMExecute(bool (*)(void const*, int), unsigned int, unsigned int, int, unsigned char*, int) @ 0x65a684
  65a507:	mov    QWORD PTR [rax],rdx
  65a50a:	mov    WORD PTR [rbp-0x12],0x4
  65a510:	mov    rax,QWORD PTR [rbp-0x28]
  65a514:	lea    rdx,[rax+0x30]
  65a518:	lea    rax,[rbp-0x12]
  65a51c:	mov    rsi,rax
  65a51f:	mov    rdi,rdx
  65a522:	call   0x66174c
  65a527:	mov    rdx,QWORD PTR [rip+0x1831bda]        # 0x1e8c108 ; reloc KNewProtocolProcess::P_ProcessChatChannel(bool (*)(void const*, int), unsigned int, unsigned int, int, unsigned char*, int) @ 0x65b584
  65a52e:	mov    QWORD PTR [rax],rdx
  65a531:	mov    rax,QWORD PTR [rbp-0x28]
  65a535:	mov    BYTE PTR [rax+0x60],0x0
  65a539:	mov    rax,QWORD PTR [rbp-0x28]
  65a53d:	mov    BYTE PTR [rax+0x61],0x0
  65a541:	mov    rax,QWORD PTR [rbp-0x28]
  65a545:	mov    BYTE PTR [rax+0x62],0x0
  65a549:	mov    rax,QWORD PTR [rbp-0x28]
  65a54d:	mov    BYTE PTR [rax+0x63],0x0
  65a551:	add    rsp,0x20
  65a555:	pop    rbx
  65a556:	pop    r12
  65a558:	leave
  65a559:	ret
  65a55a:	mov    ebx,edx
  65a55c:	mov    r12,rax
  65a55f:	mov    rax,QWORD PTR [rbp-0x28]
  65a563:	add    rax,0x30
  65a567:	mov    rdi,rax
  65a56a:	call   0x661614
  65a56f:	mov    rax,r12
  65a572:	movsxd rdx,ebx
  65a575:	jmp    0x65a577
  65a577:	mov    ebx,edx
  65a579:	mov    r12,rax
  65a57c:	mov    rax,QWORD PTR [rbp-0x28]
  65a580:	add    rax,0x20
  65a584:	mov    rdi,rax
  65a587:	call   0x6615fa
  65a58c:	mov    rax,r12
  65a58f:	movsxd rdx,ebx
  65a592:	jmp    0x65a594
  65a594:	mov    ebx,edx
  65a596:	mov    r12,rax
  65a599:	mov    rax,QWORD PTR [rbp-0x28]
  65a59d:	add    rax,0x10
  65a5a1:	mov    rdi,rax
  65a5a4:	call   0x6615fa
  65a5a9:	mov    rax,r12
  65a5ac:	movsxd rdx,ebx
  65a5af:	jmp    0x65a5b1
  65a5b1:	mov    ebx,edx
  65a5b3:	mov    r12,rax
  65a5b6:	mov    rax,QWORD PTR [rbp-0x28]
  65a5ba:	mov    rdi,rax
  65a5bd:	call   0x6615fa
  65a5c2:	mov    rax,r12
  65a5c5:	movsxd rdx,ebx
  65a5c8:	mov    rdi,rax
  65a5cb:	call   0x44b828


# ARCHIVE ENTRY: gs-architecture-static-20261003/evidence/network-func-65a5d0.asm
; EH range 0x65a5d0..0x65a684, symbol KNewProtocolProcess::~KNewProtocolProcess()
  65a5d0:	push   rbp
  65a5d1:	mov    rbp,rsp
  65a5d4:	push   r12
  65a5d6:	push   rbx
  65a5d7:	sub    rsp,0x10
  65a5db:	mov    QWORD PTR [rbp-0x18],rdi
  65a5df:	mov    rax,QWORD PTR [rbp-0x18]
  65a5e3:	add    rax,0x30
  65a5e7:	mov    rdi,rax
  65a5ea:	call   0x661614
  65a5ef:	jmp    0x65a60e
  65a5f1:	mov    ebx,edx
  65a5f3:	mov    r12,rax
  65a5f6:	mov    rax,QWORD PTR [rbp-0x18]
  65a5fa:	add    rax,0x20
  65a5fe:	mov    rdi,rax
  65a601:	call   0x6615fa
  65a606:	mov    rax,r12
  65a609:	movsxd rdx,ebx
  65a60c:	jmp    0x65a620
  65a60e:	mov    rax,QWORD PTR [rbp-0x18]
  65a612:	add    rax,0x20
  65a616:	mov    rdi,rax
  65a619:	call   0x6615fa
  65a61e:	jmp    0x65a63d
  65a620:	mov    ebx,edx
  65a622:	mov    r12,rax
  65a625:	mov    rax,QWORD PTR [rbp-0x18]
  65a629:	add    rax,0x10
  65a62d:	mov    rdi,rax
  65a630:	call   0x6615fa
  65a635:	mov    rax,r12
  65a638:	movsxd rdx,ebx
  65a63b:	jmp    0x65a64f
  65a63d:	mov    rax,QWORD PTR [rbp-0x18]
  65a641:	add    rax,0x10
  65a645:	mov    rdi,rax
  65a648:	call   0x6615fa
  65a64d:	jmp    0x65a66e
  65a64f:	mov    ebx,edx
  65a651:	mov    r12,rax
  65a654:	mov    rax,QWORD PTR [rbp-0x18]
  65a658:	mov    rdi,rax
  65a65b:	call   0x6615fa
  65a660:	mov    rax,r12
  65a663:	movsxd rdx,ebx
  65a666:	mov    rdi,rax
  65a669:	call   0x44b828
  65a66e:	mov    rax,QWORD PTR [rbp-0x18]
  65a672:	mov    rdi,rax
  65a675:	call   0x6615fa
  65a67a:	add    rsp,0x10
  65a67e:	pop    rbx
  65a67f:	pop    r12
  65a681:	leave
  65a682:	ret
  65a683:	nop


# ARCHIVE ENTRY: gs-architecture-static-20261003/evidence/network-func-65a684.asm
; EH range 0x65a684..0x65a6ee, symbol KNewProtocolProcess::P_ProcessGMExecute(bool (*)(void const*, int), unsigned int, unsigned int, int, unsigned char*, int)
  65a684:	push   rbp
  65a685:	mov    rbp,rsp
  65a688:	push   rbx
  65a689:	sub    rsp,0x48
  65a68d:	mov    QWORD PTR [rbp-0x28],rdi
  65a691:	mov    DWORD PTR [rbp-0x2c],esi
  65a694:	mov    DWORD PTR [rbp-0x30],edx
  65a697:	mov    DWORD PTR [rbp-0x34],ecx
  65a69a:	mov    QWORD PTR [rbp-0x40],r8
  65a69e:	mov    DWORD PTR [rbp-0x44],r9d
  65a6a2:	mov    rax,QWORD PTR [rbp-0x40]
  65a6a6:	mov    QWORD PTR [rbp-0x20],rax
  65a6aa:	mov    rax,QWORD PTR [rbp-0x20]
  65a6ae:	movzx  eax,BYTE PTR [rax+0x1]
  65a6b2:	cmp    al,0x21
  65a6b4:	jne    0x65a6e5
  65a6b6:	mov    rax,QWORD PTR [rbp-0x20]
  65a6ba:	mov    QWORD PTR [rbp-0x18],rax
  65a6be:	mov    rax,QWORD PTR [rbp-0x18]
  65a6c2:	movzx  eax,WORD PTR [rax+0x24]
  65a6c6:	movzx  edx,ax
  65a6c9:	mov    rax,QWORD PTR [rbp-0x40]
  65a6cd:	lea    rbx,[rax+0x26]
  65a6d1:	mov    eax,DWORD PTR [rbp-0x34]
  65a6d4:	mov    ecx,0x1
  65a6d9:	mov    rsi,rbx
  65a6dc:	mov    edi,eax
  65a6de:	call   0x7f3e74
  65a6e3:	jmp    0x65a6e6
  65a6e5:	nop
  65a6e6:	add    rsp,0x48
  65a6ea:	pop    rbx
  65a6eb:	leave
  65a6ec:	ret
  65a6ed:	nop


# ARCHIVE ENTRY: gs-architecture-static-20261003/evidence/network-func-65a81e.asm
; EH range 0x65a81e..0x65a88a, symbol unnamed
  65a81e:	push   rbp
  65a81f:	mov    rbp,rsp
  65a822:	push   rbx
  65a823:	sub    rsp,0x48
  65a827:	mov    QWORD PTR [rbp-0x28],rdi
  65a82b:	mov    QWORD PTR [rbp-0x30],rsi
  65a82f:	mov    DWORD PTR [rbp-0x34],edx
  65a832:	mov    DWORD PTR [rbp-0x38],ecx
  65a835:	mov    DWORD PTR [rbp-0x3c],r8d
  65a839:	mov    QWORD PTR [rbp-0x48],r9
  65a83d:	mov    rax,QWORD PTR [rbp-0x48]
  65a841:	mov    rdx,QWORD PTR [rbp-0x28]
  65a845:	add    rdx,0x30
  65a849:	mov    rsi,rax
  65a84c:	mov    rdi,rdx
  65a84f:	call   0x66174c
  65a854:	mov    rax,QWORD PTR [rax]
  65a857:	mov    QWORD PTR [rbp-0x18],rax
  65a85b:	cmp    QWORD PTR [rbp-0x18],0x0
  65a860:	je     0x65a883
  65a862:	mov    rdi,QWORD PTR [rbp-0x48]
  65a866:	mov    ecx,DWORD PTR [rbp-0x3c]
  65a869:	mov    edx,DWORD PTR [rbp-0x38]
  65a86c:	mov    esi,DWORD PTR [rbp-0x34]
  65a86f:	mov    rbx,QWORD PTR [rbp-0x30]
  65a873:	mov    rax,QWORD PTR [rbp-0x18]
  65a877:	mov    r9d,DWORD PTR [rbp+0x10]
  65a87b:	mov    r8,rdi
  65a87e:	mov    rdi,rbx
  65a881:	call   rax
  65a883:	add    rsp,0x48
  65a887:	pop    rbx
  65a888:	leave
  65a889:	ret


# ARCHIVE ENTRY: gs-architecture-static-20261003/evidence/network-func-65b584.asm
; EH range 0x65b584..0x65b604, symbol KNewProtocolProcess::P_ProcessChatChannel(bool (*)(void const*, int), unsigned int, unsigned int, int, unsigned char*, int)
  65b584:	push   rbp
  65b585:	mov    rbp,rsp
  65b588:	push   rbx
  65b589:	sub    rsp,0x48
  65b58d:	mov    QWORD PTR [rbp-0x28],rdi
  65b591:	mov    DWORD PTR [rbp-0x2c],esi
  65b594:	mov    DWORD PTR [rbp-0x30],edx
  65b597:	mov    DWORD PTR [rbp-0x34],ecx
  65b59a:	mov    QWORD PTR [rbp-0x40],r8
  65b59e:	mov    DWORD PTR [rbp-0x44],r9d
  65b5a2:	mov    rax,QWORD PTR [rip+0x1832f1f]        # 0x1e8e4c8 ; reloc g_GlobalVariable @ 0x1f67ea0
  65b5a9:	mov    rax,QWORD PTR [rax+0x12a9e0]
  65b5b0:	mov    edx,DWORD PTR [rbp-0x34]
  65b5b3:	mov    esi,edx
  65b5b5:	mov    rdi,rax
  65b5b8:	call   0x4d4f3c
  65b5bd:	mov    QWORD PTR [rbp-0x20],rax
  65b5c1:	cmp    QWORD PTR [rbp-0x20],0x0
  65b5c6:	je     0x65b5fd
  65b5c8:	mov    rax,QWORD PTR [rbp-0x40]
  65b5cc:	mov    QWORD PTR [rbp-0x18],rax
  65b5d0:	mov    rax,QWORD PTR [rbp-0x18]
  65b5d4:	mov    BYTE PTR [rax],0x3d
  65b5d7:	mov    rax,QWORD PTR [rip+0x1832eea]        # 0x1e8e4c8 ; reloc g_GlobalVariable @ 0x1f67ea0
  65b5de:	mov    rax,QWORD PTR [rax+0x130b20]
  65b5e5:	mov    rdx,QWORD PTR [rbp-0x20]
  65b5e9:	mov    ecx,DWORD PTR [rdx+0x2fc]
  65b5ef:	mov    edx,DWORD PTR [rbp-0x44]
  65b5f2:	mov    rbx,QWORD PTR [rbp-0x18]
  65b5f6:	mov    rsi,rbx
  65b5f9:	mov    edi,ecx
  65b5fb:	call   rax
  65b5fd:	add    rsp,0x48
  65b601:	pop    rbx
  65b602:	leave
  65b603:	ret


# ARCHIVE ENTRY: gs-architecture-static-20261003/evidence/network-func-66174c.asm
; EH range 0x66174c..0x661834, symbol unnamed
  66174c:	push   rbp
  66174d:	mov    rbp,rsp
  661750:	push   rbx
  661751:	sub    rsp,0x58
  661755:	mov    QWORD PTR [rbp-0x58],rdi
  661759:	mov    QWORD PTR [rbp-0x60],rsi
  66175d:	mov    rdx,QWORD PTR [rbp-0x60]
  661761:	mov    rax,QWORD PTR [rbp-0x58]
  661765:	mov    rsi,rdx
  661768:	mov    rdi,rax
  66176b:	call   0x661ba0
  661770:	mov    QWORD PTR [rbp-0x50],rax
  661774:	mov    rax,QWORD PTR [rbp-0x58]
  661778:	mov    rdi,rax
  66177b:	call   0x661bf6
  661780:	mov    QWORD PTR [rbp-0x40],rax
  661784:	lea    rdx,[rbp-0x40]
  661788:	lea    rax,[rbp-0x50]
  66178c:	mov    rsi,rdx
  66178f:	mov    rdi,rax
  661792:	call   0x661c10
  661797:	test   al,al
  661799:	jne    0x6617d3
  66179b:	lea    rax,[rbp-0x50]
  66179f:	mov    rdi,rax
  6617a2:	call   0x661be0
  6617a7:	mov    rbx,rax
  6617aa:	mov    rax,QWORD PTR [rbp-0x58]
  6617ae:	mov    rdi,rax
  6617b1:	call   0x661bc6
  6617b6:	mov    BYTE PTR [rbp-0x31],al
  6617b9:	mov    rcx,QWORD PTR [rbp-0x60]
  6617bd:	lea    rax,[rbp-0x31]
  6617c1:	mov    rdx,rbx
  6617c4:	mov    rsi,rcx
  6617c7:	mov    rdi,rax
  6617ca:	call   0x4fab06
  6617cf:	test   al,al
  6617d1:	je     0x6617da
  6617d3:	mov    eax,0x1
  6617d8:	jmp    0x6617df
  6617da:	mov    eax,0x0
  6617df:	test   al,al
  6617e1:	je     0x66181d
  6617e3:	mov    QWORD PTR [rbp-0x18],0x0
  6617eb:	lea    rdx,[rbp-0x18]
  6617ef:	mov    rcx,QWORD PTR [rbp-0x60]
  6617f3:	lea    rax,[rbp-0x30]
  6617f7:	mov    rsi,rcx
  6617fa:	mov    rdi,rax
  6617fd:	call   0x661c32
  661802:	lea    rdx,[rbp-0x30]
  661806:	mov    rcx,QWORD PTR [rbp-0x50]
  66180a:	mov    rax,QWORD PTR [rbp-0x58]
  66180e:	mov    rsi,rcx
  661811:	mov    rdi,rax
  661814:	call   0x661c62
  661819:	mov    QWORD PTR [rbp-0x50],rax
  66181d:	lea    rax,[rbp-0x50]
  661821:	mov    rdi,rax
  661824:	call   0x661be0
  661829:	add    rax,0x8
  66182d:	add    rsp,0x58
  661831:	pop    rbx
  661832:	leave
  661833:	ret


# ARCHIVE ENTRY: gs-architecture-static-20261003/evidence/network-func-663124.asm
; EH range 0x663124..0x663a70, symbol unnamed
  663124:	push   rbp
  663125:	mov    rbp,rsp
  663128:	sub    rsp,0x10
  66312c:	mov    QWORD PTR [rbp-0x8],rdi
  663130:	mov    rax,QWORD PTR [rbp-0x8]
  663134:	mov    edx,0x740
  663139:	mov    esi,0x0
  66313e:	mov    rdi,rax
  663141:	call   0x44b268
  663146:	mov    rax,QWORD PTR [rbp-0x8]
  66314a:	mov    rdx,QWORD PTR [rip+0x182668f]        # 0x1e897e0 ; reloc KProtocolProcess::C2S_NpcCommandSync(int, unsigned char*, int) @ 0x663bd4
  663151:	mov    QWORD PTR [rax+0x230],rdx
  663158:	mov    rax,QWORD PTR [rbp-0x8]
  66315c:	mov    QWORD PTR [rax+0x238],0x0
  663167:	mov    rax,QWORD PTR [rbp-0x8]
  66316b:	mov    rdx,QWORD PTR [rip+0x18278ee]        # 0x1e8aa60 ; reloc KProtocolProcess::C2S_NpcImmedCommandSync(int, unsigned char*, int) @ 0x663d08
  663172:	mov    QWORD PTR [rax+0x240],rdx
  663179:	mov    rax,QWORD PTR [rbp-0x8]
  66317d:	mov    QWORD PTR [rax+0x248],0x0
  663188:	mov    rax,QWORD PTR [rbp-0x8]
  66318c:	mov    rdx,QWORD PTR [rip+0x1828475]        # 0x1e8b608 ; reloc KProtocolProcess::C2S_PlayerMoveItem(int, unsigned char*, int) @ 0x663dce
  663193:	mov    QWORD PTR [rax+0x250],rdx
  66319a:	mov    rax,QWORD PTR [rbp-0x8]
  66319e:	mov    QWORD PTR [rax+0x258],0x0
  6631a9:	mov    rax,QWORD PTR [rbp-0x8]
  6631ad:	mov    rdx,QWORD PTR [rip+0x1829abc]        # 0x1e8cc70 ; reloc KProtocolProcess::C2S_Notify(int, unsigned char*, int) @ 0x6648f8
  6631b4:	mov    QWORD PTR [rax+0x260],rdx
  6631bb:	mov    rax,QWORD PTR [rbp-0x8]
  6631bf:	mov    QWORD PTR [rax+0x268],0x0
  6631ca:	mov    rax,QWORD PTR [rbp-0x8]
  6631ce:	mov    rdx,QWORD PTR [rip+0x1829413]        # 0x1e8c5e8 ; reloc KProtocolProcess::C2S_PlayerBuyCmd(int, unsigned char*, int) @ 0x668140
  6631d5:	mov    QWORD PTR [rax+0x270],rdx
  6631dc:	mov    rax,QWORD PTR [rbp-0x8]
  6631e0:	mov    QWORD PTR [rax+0x278],0x0
  6631eb:	mov    rax,QWORD PTR [rbp-0x8]
  6631ef:	mov    rdx,QWORD PTR [rip+0x182900a]        # 0x1e8c200 ; reloc KProtocolProcess::C2S_PlayerAddProperty(int, unsigned char*, int) @ 0x6681d8
  6631f6:	mov    QWORD PTR [rax+0x280],rdx
  6631fd:	mov    rax,QWORD PTR [rbp-0x8]
  663201:	mov    QWORD PTR [rax+0x288],0x0
  66320c:	mov    rax,QWORD PTR [rbp-0x8]
  663210:	mov    rdx,QWORD PTR [rip+0x1827279]        # 0x1e8a490 ; reloc KProtocolProcess::C2S_SetQuickBar(int, unsigned char*, int) @ 0x6682d0
  663217:	mov    QWORD PTR [rax+0x290],rdx
  66321e:	mov    rax,QWORD PTR [rbp-0x8]
  663222:	mov    QWORD PTR [rax+0x298],0x0
  66322d:	mov    rax,QWORD PTR [rbp-0x8]
  663231:	mov    rdx,QWORD PTR [rip+0x18298f0]        # 0x1e8cb28 ; reloc KProtocolProcess::C2S_PK(int, unsigned char*, int) @ 0x668a2a
  663238:	mov    QWORD PTR [rax+0x2b0],rdx
  66323f:	mov    rax,QWORD PTR [rbp-0x8]
  663243:	mov    QWORD PTR [rax+0x2b8],0x0
  66324e:	mov    rax,QWORD PTR [rbp-0x8]
  663252:	mov    rdx,QWORD PTR [rip+0x182635f]        # 0x1e895b8 ; reloc KProtocolProcess::C2S_Team(int, unsigned char*, int) @ 0x668b88
  663259:	mov    QWORD PTR [rax+0x2a0],rdx
  663260:	mov    rax,QWORD PTR [rbp-0x8]
  663264:	mov    QWORD PTR [rax+0x2a8],0x0
  66326f:	mov    rax,QWORD PTR [rbp-0x8]
  663273:	mov    rdx,QWORD PTR [rip+0x1828d46]        # 0x1e8bfc0 ; reloc KProtocolProcess::C2S_ItemBeset(int, unsigned char*, int) @ 0x668da4
  66327a:	mov    QWORD PTR [rax+0x2c0],rdx
  663281:	mov    rax,QWORD PTR [rbp-0x8]
  663285:	mov    QWORD PTR [rax+0x2c8],0x0
  663290:	mov    rax,QWORD PTR [rbp-0x8]
  663294:	mov    rdx,QWORD PTR [rip+0x18298ad]        # 0x1e8cb48 ; reloc KProtocolProcess::C2S_StoneEpurate(int, unsigned char*, int) @ 0x6694ca
  66329b:	mov    QWORD PTR [rax+0x320],rdx
  6632a2:	mov    rax,QWORD PTR [rbp-0x8]
  6632a6:	mov    QWORD PTR [rax+0x328],0x0
  6632b1:	mov    rax,QWORD PTR [rbp-0x8]
  6632b5:	mov    rdx,QWORD PTR [rip+0x182750c]        # 0x1e8a7c8 ; reloc KProtocolProcess::C2S_StuffEpurate(int, unsigned char*, int) @ 0x669520
  6632bc:	mov    QWORD PTR [rax+0x330],rdx
  6632c3:	mov    rax,QWORD PTR [rbp-0x8]
  6632c7:	mov    QWORD PTR [rax+0x338],0x0
  6632d2:	mov    rax,QWORD PTR [rbp-0x8]
  6632d6:	mov    rdx,QWORD PTR [rip+0x182a3e3]        # 0x1e8d6c0 ; reloc KProtocolProcess::C2S_IdentifyItem(int, unsigned char*, int) @ 0x669582
  6632dd:	mov    QWORD PTR [rax+0x2d0],rdx
  6632e4:	mov    rax,QWORD PTR [rbp-0x8]
  6632e8:	mov    QWORD PTR [rax+0x2d8],0x0
  6632f3:	mov    rax,QWORD PTR [rbp-0x8]
  6632f7:	mov    rdx,QWORD PTR [rip+0x182ac72]        # 0x1e8df70 ; reloc KProtocolProcess::C2S_CatchLifeSkill(int, unsigned char*, int) @ 0x6695de
  6632fe:	mov    QWORD PTR [rax+0x510],rdx
  663305:	mov    rax,QWORD PTR [rbp-0x8]
  663309:	mov    QWORD PTR [rax+0x518],0x0
  663314:	mov    rax,QWORD PTR [rbp-0x8]
  663318:	mov    rdx,QWORD PTR [rip+0x1829361]        # 0x1e8c680 ; reloc KProtocolProcess::C2S_ItemCompose(int, unsigned char*, int) @ 0x669114
  66331f:	mov    QWORD PTR [rax+0x2e0],rdx
  663326:	mov    rax,QWORD PTR [rbp-0x8]
  66332a:	mov    QWORD PTR [rax+0x2e8],0x0
  663335:	mov    rax,QWORD PTR [rbp-0x8]
  663339:	mov    rdx,QWORD PTR [rip+0x1829108]        # 0x1e8c448 ; reloc KProtocolProcess::C2S_ViewEquip(int, unsigned char*, int) @ 0x669ca4
  663340:	mov    QWORD PTR [rax+0x3a0],rdx
  663347:	mov    rax,QWORD PTR [rbp-0x8]
  66334b:	mov    QWORD PTR [rax+0x3a8],0x0
  663356:	mov    rax,QWORD PTR [rbp-0x8]
  66335a:	mov    rdx,QWORD PTR [rip+0x182713f]        # 0x1e8a4a0 ; reloc KProtocolProcess::C2S_TradeApplyStart(int, unsigned char*, int) @ 0x6696be
  663361:	mov    QWORD PTR [rax+0x340],rdx
  663368:	mov    rax,QWORD PTR [rbp-0x8]
  66336c:	mov    QWORD PTR [rax+0x348],0x0
  663377:	mov    rax,QWORD PTR [rbp-0x8]
  66337b:	mov    rdx,QWORD PTR [rip+0x18266ee]        # 0x1e89a70 ; reloc KProtocolProcess::C2S_TradeReplyStart(int, unsigned char*, int) @ 0x669716
  663382:	mov    QWORD PTR [rax+0x350],rdx
  663389:	mov    rax,QWORD PTR [rbp-0x8]
  66338d:	mov    QWORD PTR [rax+0x358],0x0
  663398:	mov    rax,QWORD PTR [rbp-0x8]
  66339c:	mov    rdx,QWORD PTR [rip+0x1826945]        # 0x1e89ce8 ; reloc KProtocolProcess::C2S_TradePutItem(int, unsigned char*, int) @ 0x66976e
  6633a3:	mov    QWORD PTR [rax+0x360],rdx
  6633aa:	mov    rax,QWORD PTR [rbp-0x8]
  6633ae:	mov    QWORD PTR [rax+0x368],0x0
  6633b9:	mov    rax,QWORD PTR [rbp-0x8]
  6633bd:	mov    rdx,QWORD PTR [rip+0x1828e44]        # 0x1e8c208 ; reloc KProtocolProcess::C2S_TradeGetItem(int, unsigned char*, int) @ 0x6697c6
  6633c4:	mov    QWORD PTR [rax+0x370],rdx
  6633cb:	mov    rax,QWORD PTR [rbp-0x8]
  6633cf:	mov    QWORD PTR [rax+0x378],0x0
  6633da:	mov    rax,QWORD PTR [rbp-0x8]
  6633de:	mov    rdx,QWORD PTR [rip+0x1828f13]        # 0x1e8c2f8 ; reloc KProtocolProcess::C2S_TradeMonySync(int, unsigned char*, int) @ 0x66981e
  6633e5:	mov    QWORD PTR [rax+0x380],rdx
  6633ec:	mov    rax,QWORD PTR [rbp-0x8]
  6633f0:	mov    QWORD PTR [rax+0x388],0x0
  6633fb:	mov    rax,QWORD PTR [rbp-0x8]
  6633ff:	mov    rdx,QWORD PTR [rip+0x1826b3a]        # 0x1e89f40 ; reloc KProtocolProcess::C2S_TradeStateChange(int, unsigned char*, int) @ 0x669876
  663406:	mov    QWORD PTR [rax+0x390],rdx
  66340d:	mov    rax,QWORD PTR [rbp-0x8]
  663411:	mov    QWORD PTR [rax+0x398],0x0
  66341c:	mov    rax,QWORD PTR [rbp-0x8]
  663420:	mov    rdx,QWORD PTR [rip+0x1829fd9]        # 0x1e8d400 ; reloc KProtocolProcess::C2S_ExchangeMoney(int, unsigned char*, int) @ 0x6698ce
  663427:	mov    QWORD PTR [rax+0x3b0],rdx
  66342e:	mov    rax,QWORD PTR [rbp-0x8]
  663432:	mov    QWORD PTR [rax+0x3b8],0x0
  66343d:	mov    rax,QWORD PTR [rbp-0x8]
  663441:	mov    rdx,QWORD PTR [rip+0x182afa0]        # 0x1e8e3e8 ; reloc KProtocolProcess::C2S_BoxOperation(int, unsigned char*, int) @ 0x66999e
  663448:	mov    QWORD PTR [rax+0x3c0],rdx
  66344f:	mov    rax,QWORD PTR [rbp-0x8]
  663453:	mov    QWORD PTR [rax+0x3c8],0x0
  66345e:	mov    rax,QWORD PTR [rbp-0x8]
  663462:	mov    rdx,QWORD PTR [rip+0x182833f]        # 0x1e8b7a8 ; reloc KProtocolProcess::C2S_InteractiveApply(int, unsigned char*, int) @ 0x669e22
  663469:	mov    QWORD PTR [rax+0x3d0],rdx
  663470:	mov    rax,QWORD PTR [rbp-0x8]
  663474:	mov    QWORD PTR [rax+0x3d8],0x0
  66347f:	mov    rax,QWORD PTR [rbp-0x8]
  663483:	mov    rdx,QWORD PTR [rip+0x182811e]        # 0x1e8b5a8 ; reloc KProtocolProcess::C2S_InteractiveReply(int, unsigned char*, int) @ 0x669e90
  66348a:	mov    QWORD PTR [rax+0x3e0],rdx
  663491:	mov    rax,QWORD PTR [rbp-0x8]
  663495:	mov    QWORD PTR [rax+0x3e8],0x0
  6634a0:	mov    rax,QWORD PTR [rbp-0x8]
  6634a4:	mov    rdx,QWORD PTR [rip+0x182879d]        # 0x1e8bc48 ; reloc KProtocolProcess::C2S_InteractiveClean(int, unsigned char*, int) @ 0x669efe
  6634ab:	mov    QWORD PTR [rax+0x3f0],rdx
  6634b2:	mov    rax,QWORD PTR [rbp-0x8]
  6634b6:	mov    QWORD PTR [rax+0x3f8],0x0
  6634c1:	mov    rax,QWORD PTR [rbp-0x8]
  6634c5:	mov    rdx,QWORD PTR [rip+0x18283ac]        # 0x1e8b878 ; reloc KProtocolProcess::C2S_SepxxxxxxItem(int, unsigned char*, int) @ 0x669f4e
  6634cc:	mov    QWORD PTR [rax+0x400],rdx
  6634d3:	mov    rax,QWORD PTR [rbp-0x8]
  6634d7:	mov    QWORD PTR [rax+0x408],0x0
  6634e2:	mov    rax,QWORD PTR [rbp-0x8]
  6634e6:	mov    rdx,QWORD PTR [rip+0x1829b63]        # 0x1e8d050 ; reloc KProtocolProcess::C2S_StallSetSellAdv(int, unsigned char*, int) @ 0x669fde
  6634ed:	mov    QWORD PTR [rax+0x410],rdx
  6634f4:	mov    rax,QWORD PTR [rbp-0x8]
  6634f8:	mov    QWORD PTR [rax+0x418],0x0
  663503:	mov    rax,QWORD PTR [rbp-0x8]
  663507:	mov    rdx,QWORD PTR [rip+0x18272d2]        # 0x1e8a7e0 ; reloc KProtocolProcess::C2S_StallMarkPrice(int, unsigned char*, int) @ 0x66a014
  66350e:	mov    QWORD PTR [rax+0x420],rdx
  663515:	mov    rax,QWORD PTR [rbp-0x8]
  663519:	mov    QWORD PTR [rax+0x428],0x0
  663524:	mov    rax,QWORD PTR [rbp-0x8]
  663528:	mov    rdx,QWORD PTR [rip+0x1826f19]        # 0x1e8a448 ; reloc KProtocolProcess::C2S_StallSetSellState(int, unsigned char*, int) @ 0x66a0b0
  66352f:	mov    QWORD PTR [rax+0x430],rdx
  663536:	mov    rax,QWORD PTR [rbp-0x8]
  66353a:	mov    QWORD PTR [rax+0x438],0x0
  663545:	mov    rax,QWORD PTR [rbp-0x8]
  663549:	mov    rdx,QWORD PTR [rip+0x1826c40]        # 0x1e8a190 ; reloc KProtocolProcess::C2S_StallViewStall(int, unsigned char*, int) @ 0x66a0f2
  663550:	mov    QWORD PTR [rax+0x440],rdx
  663557:	mov    rax,QWORD PTR [rbp-0x8]
  66355b:	mov    QWORD PTR [rax+0x448],0x0
  663566:	mov    rax,QWORD PTR [rbp-0x8]
  66356a:	mov    rdx,QWORD PTR [rip+0x1828e2f]        # 0x1e8c3a0 ; reloc KProtocolProcess::C2S_StallBuy(int, unsigned char*, int) @ 0x66a12c
  663571:	mov    QWORD PTR [rax+0x450],rdx
  663578:	mov    rax,QWORD PTR [rbp-0x8]
  66357c:	mov    QWORD PTR [rax+0x458],0x0
  663587:	mov    rax,QWORD PTR [rbp-0x8]
  66358b:	mov    rdx,QWORD PTR [rip+0x182928e]        # 0x1e8c820 ; reloc KProtocolProcess::C2S_SetMoodPhrase(int, unsigned char*, int) @ 0x66a186
  663592:	mov    QWORD PTR [rax+0x460],rdx
  663599:	mov    rax,QWORD PTR [rbp-0x8]
  66359d:	mov    QWORD PTR [rax+0x468],0x0
  6635a8:	mov    rax,QWORD PTR [rbp-0x8]
  6635ac:	mov    rdx,QWORD PTR [rip+0x1828c0d]        # 0x1e8c1c0 ; reloc KProtocolProcess::C2S_SyncCompList(int, unsigned char*, int) @ 0x66a1ea
  6635b3:	mov    QWORD PTR [rax+0x470],rdx
  6635ba:	mov    rax,QWORD PTR [rbp-0x8]
  6635be:	mov    QWORD PTR [rax+0x478],0x0
  6635c9:	mov    rax,QWORD PTR [rbp-0x8]
  6635cd:	mov    rdx,QWORD PTR [rip+0x1828e4c]        # 0x1e8c420 ; reloc KProtocolProcess::C2S_NewTongHanlder(int, unsigned char*, int) @ 0x66a230
  6635d4:	mov    QWORD PTR [rax+0x480],rdx
  6635db:	mov    rax,QWORD PTR [rbp-0x8]
  6635df:	mov    QWORD PTR [rax+0x488],0x0
  6635ea:	mov    rax,QWORD PTR [rbp-0x8]
  6635ee:	mov    rdx,QWORD PTR [rip+0x1829d83]        # 0x1e8d378 ; reloc KProtocolProcess::C2S_WantedBossHandler(int, unsigned char*, int) @ 0x66a264
  6635f5:	mov    QWORD PTR [rax+0x6a0],rdx
  6635fc:	mov    rax,QWORD PTR [rbp-0x8]
  663600:	mov    QWORD PTR [rax+0x6a8],0x0
  66360b:	mov    rax,QWORD PTR [rbp-0x8]
  66360f:	mov    rdx,QWORD PTR [rip+0x18263f2]        # 0x1e89a08 ; reloc KProtocolProcess::C2S_GamePlugAnti(int, unsigned char*, int) @ 0x66a298
  663616:	mov    QWORD PTR [rax+0x490],rdx
  66361d:	mov    rax,QWORD PTR [rbp-0x8]
  663621:	mov    QWORD PTR [rax+0x498],0x0
  66362c:	mov    rax,QWORD PTR [rbp-0x8]
  663630:	mov    rdx,QWORD PTR [rip+0x1827349]        # 0x1e8a980 ; reloc KProtocolProcess::C2S_RandomTaskCallBack(int, unsigned char*, int) @ 0x66a3c6
  663637:	mov    QWORD PTR [rax+0x4a0],rdx
  66363e:	mov    rax,QWORD PTR [rbp-0x8]
  663642:	mov    QWORD PTR [rax+0x4a8],0x0
  66364d:	mov    rax,QWORD PTR [rbp-0x8]
  663651:	mov    rdx,QWORD PTR [rip+0x1826078]        # 0x1e896d0 ; reloc KProtocolProcess::C2S_DynChannelMsg(int, unsigned char*, int) @ 0x66a434
  663658:	mov    QWORD PTR [rax+0x4b0],rdx
  66365f:	mov    rax,QWORD PTR [rbp-0x8]
  663663:	mov    QWORD PTR [rax+0x4b8],0x0
  66366e:	mov    rax,QWORD PTR [rbp-0x8]
  663672:	mov    rdx,QWORD PTR [rip+0x1827a7f]        # 0x1e8b0f8 ; reloc KProtocolProcess::C2S_CommonInputString(int, unsigned char*, int) @ 0x66a4b0
  663679:	mov    QWORD PTR [rax+0x4c0],rdx
  663680:	mov    rax,QWORD PTR [rbp-0x8]
  663684:	mov    QWORD PTR [rax+0x4c8],0x0
  66368f:	mov    rax,QWORD PTR [rbp-0x8]
  663693:	mov    rdx,QWORD PTR [rip+0x1828696]        # 0x1e8bd30 ; reloc KProtocolProcess::C2S_CommonInputNumber(int, unsigned char*, int) @ 0x66a552
  66369a:	mov    QWORD PTR [rax+0x4d0],rdx
  6636a1:	mov    rax,QWORD PTR [rbp-0x8]
  6636a5:	mov    QWORD PTR [rax+0x4d8],0x0
  6636b0:	mov    rax,QWORD PTR [rbp-0x8]
  6636b4:	mov    rdx,QWORD PTR [rip+0x18292a5]        # 0x1e8c960 ; reloc KProtocolProcess::C2S_LingShiCompose(int, unsigned char*, int) @ 0x66a328
  6636bb:	mov    QWORD PTR [rax+0x500],rdx
  6636c2:	mov    rax,QWORD PTR [rbp-0x8]
  6636c6:	mov    QWORD PTR [rax+0x508],0x0
  6636d1:	mov    rax,QWORD PTR [rbp-0x8]
  6636d5:	mov    rdx,QWORD PTR [rip+0x18273cc]        # 0x1e8aaa8 ; reloc KProtocolProcess::C2S_RollAItem(int, unsigned char*, int) @ 0x66a5f4
  6636dc:	mov    QWORD PTR [rax+0x520],rdx
  6636e3:	mov    rax,QWORD PTR [rbp-0x8]
  6636e7:	mov    QWORD PTR [rax+0x528],0x0
  6636f2:	mov    rax,QWORD PTR [rbp-0x8]
  6636f6:	mov    rdx,QWORD PTR [rip+0x1829af3]        # 0x1e8d1f0 ; reloc KProtocolProcess::C2S_CountDownChoice(int, unsigned char*, int) @ 0x66a6ee
  6636fd:	mov    QWORD PTR [rax+0x530],rdx
  663704:	mov    rax,QWORD PTR [rbp-0x8]
  663708:	mov    QWORD PTR [rax+0x538],0x0
  663713:	mov    rax,QWORD PTR [rbp-0x8]
  663717:	mov    rdx,QWORD PTR [rip+0x182625a]        # 0x1e89978 ; reloc KProtocolProcess::C2S_ItemLockOp(int, unsigned char*, int) @ 0x66aaa6
  66371e:	mov    QWORD PTR [rax+0x540],rdx
  663725:	mov    rax,QWORD PTR [rbp-0x8]
  663729:	mov    QWORD PTR [rax+0x548],0x0
  663734:	mov    rax,QWORD PTR [rbp-0x8]
  663738:	mov    rdx,QWORD PTR [rip+0x1826e59]        # 0x1e8a598 ; reloc KProtocolProcess::C2S_NotifyBig(int, unsigned char*, int) @ 0x663e8e
  66373f:	mov    QWORD PTR [rax+0x550],rdx
  663746:	mov    rax,QWORD PTR [rbp-0x8]
  66374a:	mov    QWORD PTR [rax+0x558],0x0
  663755:	mov    rax,QWORD PTR [rbp-0x8]
  663759:	mov    rdx,QWORD PTR [rip+0x18268a8]        # 0x1e8a008 ; reloc KProtocolProcess::C2S_MasterPrentice(int, unsigned char*, int) @ 0x66b164
  663760:	mov    QWORD PTR [rax+0x570],rdx
  663767:	mov    rax,QWORD PTR [rbp-0x8]
  66376b:	mov    QWORD PTR [rax+0x578],0x0
  663776:	mov    rax,QWORD PTR [rbp-0x8]
  66377a:	mov    rdx,QWORD PTR [rip+0x182611f]        # 0x1e898a0 ; reloc KProtocolProcess::C2S_BaGuaSuit(int, unsigned char*, int) @ 0x66b57a
  663781:	mov    QWORD PTR [rax+0x580],rdx
  663788:	mov    rax,QWORD PTR [rbp-0x8]
  66378c:	mov    QWORD PTR [rax+0x588],0x0
  663797:	mov    rax,QWORD PTR [rbp-0x8]
  66379b:	mov    rdx,QWORD PTR [rip+0x1827e7e]        # 0x1e8b620 ; reloc KProtocolProcess::C2S_UpgradeSwordCollectorEquipmentUpgrade(int, unsigned char*, int) @ 0x66b712
  6637a2:	mov    QWORD PTR [rax+0x590],rdx
  6637a9:	mov    rax,QWORD PTR [rbp-0x8]
  6637ad:	mov    QWORD PTR [rax+0x598],0x0
  6637b8:	mov    rax,QWORD PTR [rbp-0x8]
  6637bc:	mov    rdx,QWORD PTR [rip+0x1827385]        # 0x1e8ab48 ; reloc KProtocolProcess::C2S_UpgradeSwordCollectorEquipmentClean(int, unsigned char*, int) @ 0x66b778
  6637c3:	mov    QWORD PTR [rax+0x5a0],rdx
  6637ca:	mov    rax,QWORD PTR [rbp-0x8]
  6637ce:	mov    QWORD PTR [rax+0x5a8],0x0
  6637d9:	mov    rax,QWORD PTR [rbp-0x8]
  6637dd:	mov    rdx,QWORD PTR [rip+0x1828c24]        # 0x1e8c408 ; reloc KProtocolProcess::C2S_GetNewbieGift(int, unsigned char*, int) @ 0x66b8aa
  6637e4:	mov    QWORD PTR [rax+0x600],rdx
  6637eb:	mov    rax,QWORD PTR [rbp-0x8]
  6637ef:	mov    QWORD PTR [rax+0x608],0x0
  6637fa:	mov    rax,QWORD PTR [rbp-0x8]
  6637fe:	mov    rdx,QWORD PTR [rip+0x182aa0b]        # 0x1e8e210 ; reloc KProtocolProcess::C2S_GestConventionOperation(int, unsigned char*, int) @ 0x66ad3c
  663805:	mov    QWORD PTR [rax+0x5b0],rdx
  66380c:	mov    rax,QWORD PTR [rbp-0x8]
  663810:	mov    QWORD PTR [rax+0x5b8],0x0
  66381b:	mov    rax,QWORD PTR [rbp-0x8]
  66381f:	mov    rdx,QWORD PTR [rip+0x1829152]        # 0x1e8c978 ; reloc KProtocolProcess::C2S_GestConventionRankOp(int, unsigned char*, int) @ 0x66b0bc
  663826:	mov    QWORD PTR [rax+0x5c0],rdx
  66382d:	mov    rax,QWORD PTR [rbp-0x8]
  663831:	mov    QWORD PTR [rax+0x5c8],0x0
  66383c:	mov    rax,QWORD PTR [rbp-0x8]
  663840:	mov    rdx,QWORD PTR [rip+0x1828821]        # 0x1e8c068 ; reloc KProtocolProcess::C2S_QueryPlayerPos(int, unsigned char*, int) @ 0x66b948
  663847:	mov    QWORD PTR [rax+0x5f0],rdx
  66384e:	mov    rax,QWORD PTR [rbp-0x8]
  663852:	mov    QWORD PTR [rax+0x5f8],0x0
  66385d:	mov    rax,QWORD PTR [rbp-0x8]
  663861:	mov    rdx,QWORD PTR [rip+0x1826808]        # 0x1e8a070 ; reloc KProtocolProcess::C2S_ComposeSilingMountBegin(int, unsigned char*, int) @ 0x66b7de
  663868:	mov    QWORD PTR [rax+0x610],rdx
  66386f:	mov    rax,QWORD PTR [rbp-0x8]
  663873:	mov    QWORD PTR [rax+0x618],0x0
  66387e:	mov    rax,QWORD PTR [rbp-0x8]
  663882:	mov    rdx,QWORD PTR [rip+0x1828c77]        # 0x1e8c500 ; reloc KProtocolProcess::C2S_ItemEnhance2(int, unsigned char*, int) @ 0x6691a4
  663889:	mov    QWORD PTR [rax+0x300],rdx
  663890:	mov    rax,QWORD PTR [rbp-0x8]
  663894:	mov    QWORD PTR [rax+0x308],0x0
  66389f:	mov    rax,QWORD PTR [rbp-0x8]
  6638a3:	mov    rdx,QWORD PTR [rip+0x1827ca6]        # 0x1e8b550 ; reloc KProtocolProcess::C2S_CleanEnhance2Room(int, unsigned char*, int) @ 0x66923a
  6638aa:	mov    QWORD PTR [rax+0x310],rdx
  6638b1:	mov    rax,QWORD PTR [rbp-0x8]
  6638b5:	mov    QWORD PTR [rax+0x318],0x0
  6638c0:	mov    rax,QWORD PTR [rbp-0x8]
  6638c4:	mov    rdx,QWORD PTR [rip+0x18282e5]        # 0x1e8bbb0 ; reloc KProtocolProcess::C2S_CollectionOper(int, unsigned char*, int) @ 0x6692ce
  6638cb:	mov    QWORD PTR [rax+0x640],rdx
  6638d2:	mov    rax,QWORD PTR [rbp-0x8]
  6638d6:	mov    QWORD PTR [rax+0x648],0x0
  6638e1:	mov    rax,QWORD PTR [rbp-0x8]
  6638e5:	mov    rdx,QWORD PTR [rip+0x18280cc]        # 0x1e8b9b8 ; reloc KProtocolProcess::C2S_ComposeSilingMountCancel(int, unsigned char*, int) @ 0x66b844
  6638ec:	mov    QWORD PTR [rax+0x620],rdx
  6638f3:	mov    rax,QWORD PTR [rbp-0x8]
  6638f7:	mov    QWORD PTR [rax+0x628],0x0
  663902:	mov    rax,QWORD PTR [rbp-0x8]
  663906:	mov    rdx,QWORD PTR [rip+0x1827abb]        # 0x1e8b3c8 ; reloc KProtocolProcess::C2S_Mail_Operation(int, unsigned char*, int) @ 0x66b9d2
  66390d:	mov    QWORD PTR [rax+0x690],rdx
  663914:	mov    rax,QWORD PTR [rbp-0x8]
  663918:	mov    QWORD PTR [rax+0x698],0x0
  663923:	mov    rax,QWORD PTR [rbp-0x8]
  663927:	mov    rdx,QWORD PTR [rip+0x18265b2]        # 0x1e89ee0 ; reloc KProtocolProcess::C2S_OnNotifyString(int, unsigned char*, int) @ 0x66c018
  66392e:	mov    QWORD PTR [rax+0x630],rdx
  663935:	mov    rax,QWORD PTR [rbp-0x8]
  663939:	mov    QWORD PTR [rax+0x638],0x0
  663944:	mov    rax,QWORD PTR [rbp-0x8]
  663948:	mov    rdx,QWORD PTR [rip+0x1829ee9]        # 0x1e8d838 ; reloc KProtocolProcess::C2S_PlayerSelectResult(int, unsigned char*, int) @ 0x66bd94
  66394f:	mov    QWORD PTR [rax+0x650],rdx
  663956:	mov    rax,QWORD PTR [rbp-0x8]
  66395a:	mov    QWORD PTR [rax+0x658],0x0
  663965:	mov    rax,QWORD PTR [rbp-0x8]
  663969:	mov    rdx,QWORD PTR [rip+0x1826bf8]        # 0x1e8a568 ; reloc KProtocolProcess::C2S_Sync_Require(int, unsigned char*, int) @ 0x66be72
  663970:	mov    QWORD PTR [rax+0x660],rdx
  663977:	mov    rax,QWORD PTR [rbp-0x8]
  66397b:	mov    QWORD PTR [rax+0x668],0x0
  663986:	mov    rax,QWORD PTR [rbp-0x8]
  66398a:	mov    rdx,QWORD PTR [rip+0x182936f]        # 0x1e8cd00 ; reloc KProtocolProcess::C2S_Agent_Require(int, unsigned char*, int) @ 0x66bf76
  663991:	mov    QWORD PTR [rax+0x670],rdx
  663998:	mov    rax,QWORD PTR [rbp-0x8]
  66399c:	mov    QWORD PTR [rax+0x678],0x0
  6639a7:	mov    rax,QWORD PTR [rbp-0x8]
  6639ab:	mov    rdx,QWORD PTR [rip+0x182ab26]        # 0x1e8e4d8 ; reloc KProtocolProcess::C2S_FightTeamNotify(int, unsigned char*, int) @ 0x66c09c
  6639b2:	mov    QWORD PTR [rax+0x680],rdx
  6639b9:	mov    rax,QWORD PTR [rbp-0x8]
  6639bd:	mov    QWORD PTR [rax+0x688],0x0
  6639c8:	mov    rax,QWORD PTR [rbp-0x8]
  6639cc:	mov    rdx,QWORD PTR [rip+0x1826445]        # 0x1e89e18 ; reloc KProtocolProcess::C2S_IdentifyLeftPearl(int, unsigned char*, int) @ 0x66c106
  6639d3:	mov    QWORD PTR [rax+0x6b0],rdx
  6639da:	mov    rax,QWORD PTR [rbp-0x8]
  6639de:	mov    QWORD PTR [rax+0x6b8],0x0
  6639e9:	mov    rax,QWORD PTR [rbp-0x8]
  6639ed:	mov    rdx,QWORD PTR [rip+0x182858c]        # 0x1e8bf80 ; reloc KProtocolProcess::C2S_QuenchLeftPearl(int, unsigned char*, int) @ 0x66c28c
  6639f4:	mov    QWORD PTR [rax+0x6c0],rdx
  6639fb:	mov    rax,QWORD PTR [rbp-0x8]
  6639ff:	mov    QWORD PTR [rax+0x6c8],0x0
  663a0a:	mov    rax,QWORD PTR [rbp-0x8]
  663a0e:	mov    rdx,QWORD PTR [rip+0x182a6db]        # 0x1e8e0f0 ; reloc KProtocolProcess::C2S_DisassembleLeftPearl(int, unsigned char*, int) @ 0x66c426
  663a15:	mov    QWORD PTR [rax+0x6d0],rdx
  663a1c:	mov    rax,QWORD PTR [rbp-0x8]
  663a20:	mov    QWORD PTR [rax+0x6d8],0x0
  663a2b:	mov    rax,QWORD PTR [rbp-0x8]
  663a2f:	mov    rdx,QWORD PTR [rip+0x182826a]        # 0x1e8bca0 ; reloc KProtocolProcess::C2S_ActCDKGetAward(int, unsigned char*, int) @ 0x66c5be
  663a36:	mov    QWORD PTR [rax+0x6e0],rdx
  663a3d:	mov    rax,QWORD PTR [rbp-0x8]
  663a41:	mov    QWORD PTR [rax+0x6e8],0x0
  663a4c:	mov    rax,QWORD PTR [rbp-0x8]
  663a50:	mov    rdx,QWORD PTR [rip+0x1826479]        # 0x1e89ed0 ; reloc KProtocolProcess::C2S_ActiveCode(int, unsigned char*, int) @ 0x66c6c4
  663a57:	mov    QWORD PTR [rax+0x6f0],rdx
  663a5e:	mov    rax,QWORD PTR [rbp-0x8]
  663a62:	mov    QWORD PTR [rax+0x6f8],0x0
  663a6d:	leave
  663a6e:	ret
  663a6f:	nop


# ARCHIVE ENTRY: gs-architecture-static-20261003/evidence/network-func-663a7a.asm
; EH range 0x663a7a..0x663bd4, symbol unnamed
  663a7a:	push   rbp
  663a7b:	mov    rbp,rsp
  663a7e:	push   rbx
  663a7f:	sub    rsp,0x38
  663a83:	mov    QWORD PTR [rbp-0x28],rdi
  663a87:	mov    DWORD PTR [rbp-0x2c],esi
  663a8a:	mov    QWORD PTR [rbp-0x38],rdx
  663a8e:	mov    DWORD PTR [rbp-0x3c],ecx
  663a91:	cmp    QWORD PTR [rbp-0x38],0x0
  663a96:	je     0x663aae
  663a98:	mov    rax,QWORD PTR [rbp-0x38]
  663a9c:	movzx  eax,BYTE PTR [rax]
  663a9f:	cmp    al,0x1f
  663aa1:	jbe    0x663aae
  663aa3:	mov    rax,QWORD PTR [rbp-0x38]
  663aa7:	movzx  eax,BYTE PTR [rax]
  663aaa:	cmp    al,0x73
  663aac:	jbe    0x663af6
  663aae:	cmp    QWORD PTR [rbp-0x38],0x0
  663ab3:	je     0x663ac1
  663ab5:	mov    rax,QWORD PTR [rbp-0x38]
  663ab9:	movzx  eax,BYTE PTR [rax]
  663abc:	movzx  eax,al
  663abf:	jmp    0x663ac6
  663ac1:	mov    eax,0xffffffff
  663ac6:	mov    ecx,DWORD PTR [rbp-0x3c]
  663ac9:	mov    edx,DWORD PTR [rbp-0x2c]
  663acc:	mov    r9d,ecx
  663acf:	mov    r8d,edx
  663ad2:	mov    ecx,eax
  663ad4:	lea    rdx,[rip+0xd494ae]        # 0x13acf89 ; 'ProcessNetMsg'
  663adb:	lea    rsi,[rip+0xd46cfe]        # 0x13aa7e0 ; '[net cheat]%s invalid msg %d idx=%d size=%d'
  663ae2:	mov    edi,0x1000003
  663ae7:	mov    eax,0x0
  663aec:	call   0xf6029c
  663af1:	jmp    0x663bcd
  663af6:	mov    rax,QWORD PTR [rbp-0x38]
  663afa:	movzx  eax,BYTE PTR [rax]
  663afd:	mov    BYTE PTR [rbp-0x11],al
  663b00:	movzx  edx,BYTE PTR [rbp-0x11]
  663b04:	mov    rax,QWORD PTR [rbp-0x28]
  663b08:	movsxd rdx,edx
  663b0b:	shl    rdx,0x4
  663b0f:	mov    rax,QWORD PTR [rdx+rax*1]
  663b13:	test   rax,rax
  663b16:	je     0x663bcd
  663b1c:	call   0x10c8250
  663b21:	test   al,al
  663b23:	sete   al
  663b26:	test   al,al
  663b28:	jne    0x663bcc
  663b2e:	movzx  edx,BYTE PTR [rbp-0x11]
  663b32:	mov    rax,QWORD PTR [rbp-0x28]
  663b36:	movsxd rdx,edx
  663b39:	shl    rdx,0x4
  663b3d:	mov    rax,QWORD PTR [rdx+rax*1]
  663b41:	and    eax,0x1
  663b44:	test   al,al
  663b46:	je     0x663b88
  663b48:	movzx  edx,BYTE PTR [rbp-0x11]
  663b4c:	mov    rax,QWORD PTR [rbp-0x28]
  663b50:	movsxd rdx,edx
  663b53:	shl    rdx,0x4
  663b57:	add    rax,rdx
  663b5a:	add    rax,0x8
  663b5e:	mov    rax,QWORD PTR [rax]
  663b61:	add    rax,QWORD PTR [rbp-0x28]
  663b65:	mov    rdx,QWORD PTR [rax]
  663b68:	movzx  ecx,BYTE PTR [rbp-0x11]
  663b6c:	mov    rax,QWORD PTR [rbp-0x28]
  663b70:	movsxd rcx,ecx
  663b73:	shl    rcx,0x4
  663b77:	mov    rax,QWORD PTR [rcx+rax*1]
  663b7b:	sub    rax,0x1
  663b7f:	lea    rax,[rdx+rax*1]
  663b83:	mov    rax,QWORD PTR [rax]
  663b86:	jmp    0x663b9b
  663b88:	movzx  edx,BYTE PTR [rbp-0x11]
  663b8c:	mov    rax,QWORD PTR [rbp-0x28]
  663b90:	movsxd rdx,edx
  663b93:	shl    rdx,0x4
  663b97:	mov    rax,QWORD PTR [rdx+rax*1]
  663b9b:	movzx  ecx,BYTE PTR [rbp-0x11]
  663b9f:	mov    rdx,QWORD PTR [rbp-0x28]
  663ba3:	movsxd rcx,ecx
  663ba6:	shl    rcx,0x4
  663baa:	add    rdx,rcx
  663bad:	add    rdx,0x8
  663bb1:	mov    rdx,QWORD PTR [rdx]
  663bb4:	mov    rbx,rdx
  663bb7:	add    rbx,QWORD PTR [rbp-0x28]
  663bbb:	mov    ecx,DWORD PTR [rbp-0x3c]
  663bbe:	mov    rdx,QWORD PTR [rbp-0x38]
  663bc2:	mov    esi,DWORD PTR [rbp-0x2c]
  663bc5:	mov    rdi,rbx
  663bc8:	call   rax
  663bca:	jmp    0x663bcd
  663bcc:	nop
  663bcd:	add    rsp,0x38
  663bd1:	pop    rbx
  663bd2:	leave
  663bd3:	ret


# ARCHIVE ENTRY: gs-architecture-static-20261003/evidence/network-func-663bd4.asm
; EH range 0x663bd4..0x663d08, symbol KProtocolProcess::C2S_NpcCommandSync(int, unsigned char*, int)
  663bd4:	push   rbp
  663bd5:	mov    rbp,rsp
  663bd8:	push   rbx
  663bd9:	sub    rsp,0x78
  663bdd:	mov    QWORD PTR [rbp-0x48],rdi
  663be1:	mov    DWORD PTR [rbp-0x4c],esi
  663be4:	mov    QWORD PTR [rbp-0x58],rdx
  663be8:	mov    DWORD PTR [rbp-0x5c],ecx
  663beb:	mov    rax,QWORD PTR [rbp-0x58]
  663bef:	mov    QWORD PTR [rbp-0x38],rax
  663bf3:	mov    rax,QWORD PTR [rip+0x182a8ce]        # 0x1e8e4c8 ; reloc g_GlobalVariable @ 0x1f67ea0
  663bfa:	mov    rax,QWORD PTR [rax+0x12a9e0]
  663c01:	mov    edx,DWORD PTR [rbp-0x4c]
  663c04:	mov    esi,edx
  663c06:	mov    rdi,rax
  663c09:	call   0x4d4f3c
  663c0e:	mov    QWORD PTR [rbp-0x30],rax
  663c12:	cmp    QWORD PTR [rbp-0x30],0x0
  663c17:	je     0x663d00
  663c1d:	mov    rax,QWORD PTR [rbp-0x30]
  663c21:	mov    edx,DWORD PTR [rax+0x178]
  663c27:	mov    rax,QWORD PTR [rip+0x182a89a]        # 0x1e8e4c8 ; reloc g_GlobalVariable @ 0x1f67ea0
  663c2e:	mov    rax,QWORD PTR [rax+0x12a9e8]
  663c35:	mov    esi,edx
  663c37:	mov    rdi,rax
  663c3a:	call   0x4bb42e
  663c3f:	mov    QWORD PTR [rbp-0x28],rax
  663c43:	cmp    QWORD PTR [rbp-0x28],0x0
  663c48:	je     0x663d00
  663c4e:	mov    rax,QWORD PTR [rbp-0x38]
  663c52:	movzx  eax,BYTE PTR [rax+0x5]
  663c56:	cmp    al,0x1a
  663c58:	je     0x663cff
  663c5e:	mov    rax,QWORD PTR [rbp-0x38]
  663c62:	mov    eax,DWORD PTR [rax+0xe]
  663c65:	mov    DWORD PTR [rbp-0x1c],eax
  663c68:	mov    DWORD PTR [rbp-0x18],0x0
  663c6f:	mov    DWORD PTR [rbp-0x14],0x0
  663c76:	mov    rax,QWORD PTR [rbp-0x38]
  663c7a:	movzx  eax,BYTE PTR [rax+0x5]
  663c7e:	cmp    al,0x3
  663c80:	jne    0x663c98
  663c82:	mov    rax,QWORD PTR [rbp-0x38]
  663c86:	mov    eax,DWORD PTR [rax+0x12]
  663c89:	mov    DWORD PTR [rbp-0x18],eax
  663c8c:	mov    rax,QWORD PTR [rbp-0x38]
  663c90:	mov    eax,DWORD PTR [rax+0x16]
  663c93:	mov    DWORD PTR [rbp-0x14],eax
  663c96:	jmp    0x663cb3
  663c98:	mov    rax,QWORD PTR [rbp-0x38]
  663c9c:	movzx  eax,BYTE PTR [rax+0x5]
  663ca0:	cmp    al,0x2
  663ca2:	jne    0x663cb3
  663ca4:	mov    rax,QWORD PTR [rbp-0x38]
  663ca8:	mov    eax,DWORD PTR [rax+0xe]
  663cab:	and    eax,0xffff
  663cb0:	mov    DWORD PTR [rbp-0x1c],eax
  663cb3:	mov    rax,QWORD PTR [rbp-0x38]
  663cb7:	mov    ecx,DWORD PTR [rax+0xa]
  663cba:	mov    rax,QWORD PTR [rbp-0x38]
  663cbe:	mov    edx,DWORD PTR [rax+0x6]
  663cc1:	mov    rax,QWORD PTR [rbp-0x38]
  663cc5:	movzx  eax,BYTE PTR [rax+0x5]
  663cc9:	movzx  ebx,al
  663ccc:	mov    r8d,DWORD PTR [rbp-0x18]
  663cd0:	mov    edi,DWORD PTR [rbp-0x1c]
  663cd3:	mov    rax,QWORD PTR [rbp-0x28]
  663cd7:	mov    DWORD PTR [rsp+0x10],0x0
  663cdf:	mov    DWORD PTR [rsp+0x8],0x0
  663ce7:	mov    esi,DWORD PTR [rbp-0x14]
  663cea:	mov    DWORD PTR [rsp],esi
  663ced:	mov    r9d,r8d
  663cf0:	mov    r8d,edi
  663cf3:	mov    esi,ebx
  663cf5:	mov    rdi,rax
  663cf8:	call   0x5aca52
  663cfd:	jmp    0x663d00
  663cff:	nop
  663d00:	add    rsp,0x78
  663d04:	pop    rbx
  663d05:	leave
  663d06:	ret
  663d07:	nop


# ARCHIVE ENTRY: gs-architecture-static-20261003/evidence/network-func-663d08.asm
; EH range 0x663d08..0x663dce, symbol KProtocolProcess::C2S_NpcImmedCommandSync(int, unsigned char*, int)
  663d08:	push   rbp
  663d09:	mov    rbp,rsp
  663d0c:	push   rbx
  663d0d:	sub    rsp,0x58
  663d11:	mov    QWORD PTR [rbp-0x38],rdi
  663d15:	mov    DWORD PTR [rbp-0x3c],esi
  663d18:	mov    QWORD PTR [rbp-0x48],rdx
  663d1c:	mov    DWORD PTR [rbp-0x4c],ecx
  663d1f:	mov    rax,QWORD PTR [rbp-0x48]
  663d23:	mov    QWORD PTR [rbp-0x28],rax
  663d27:	mov    rax,QWORD PTR [rip+0x182a79a]        # 0x1e8e4c8 ; reloc g_GlobalVariable @ 0x1f67ea0
  663d2e:	mov    rax,QWORD PTR [rax+0x12a9e0]
  663d35:	mov    edx,DWORD PTR [rbp-0x3c]
  663d38:	mov    esi,edx
  663d3a:	mov    rdi,rax
  663d3d:	call   0x4d4f3c
  663d42:	mov    QWORD PTR [rbp-0x20],rax
  663d46:	cmp    QWORD PTR [rbp-0x20],0x0
  663d4b:	je     0x663dc7
  663d4d:	mov    rax,QWORD PTR [rbp-0x20]
  663d51:	mov    edx,DWORD PTR [rax+0x178]
  663d57:	mov    rax,QWORD PTR [rip+0x182a76a]        # 0x1e8e4c8 ; reloc g_GlobalVariable @ 0x1f67ea0
  663d5e:	mov    rax,QWORD PTR [rax+0x12a9e8]
  663d65:	mov    esi,edx
  663d67:	mov    rdi,rax
  663d6a:	call   0x4bb42e
  663d6f:	mov    QWORD PTR [rbp-0x18],rax
  663d73:	cmp    QWORD PTR [rbp-0x18],0x0
  663d78:	je     0x663dc7
  663d7a:	mov    rax,QWORD PTR [rbp-0x28]
  663d7e:	mov    eax,DWORD PTR [rax+0xe]
  663d81:	cdqe
  663d83:	mov    rsi,rax
  663d86:	mov    rax,QWORD PTR [rbp-0x28]
  663d8a:	mov    eax,DWORD PTR [rax+0xa]
  663d8d:	cdqe
  663d8f:	mov    rcx,rax
  663d92:	mov    rax,QWORD PTR [rbp-0x28]
  663d96:	mov    eax,DWORD PTR [rax+0x6]
  663d99:	cdqe
  663d9b:	mov    rdx,rax
  663d9e:	mov    rax,QWORD PTR [rbp-0x28]
  663da2:	movzx  eax,BYTE PTR [rax+0x5]
  663da6:	movzx  ebx,al
  663da9:	mov    rax,QWORD PTR [rbp-0x18]
  663dad:	mov    DWORD PTR [rsp],0x0
  663db4:	mov    r9d,0x0
  663dba:	mov    r8,rsi
  663dbd:	mov    esi,ebx
  663dbf:	mov    rdi,rax
  663dc2:	call   0x5ab1b0
  663dc7:	add    rsp,0x58
  663dcb:	pop    rbx
  663dcc:	leave
  663dcd:	ret


# ARCHIVE ENTRY: gs-architecture-static-20261003/evidence/network-func-663dce.asm
; EH range 0x663dce..0x663e8e, symbol KProtocolProcess::C2S_PlayerMoveItem(int, unsigned char*, int)
  663dce:	push   rbp
  663dcf:	mov    rbp,rsp
  663dd2:	push   rbx
  663dd3:	sub    rsp,0x58
  663dd7:	mov    QWORD PTR [rbp-0x48],rdi
  663ddb:	mov    DWORD PTR [rbp-0x4c],esi
  663dde:	mov    QWORD PTR [rbp-0x58],rdx
  663de2:	mov    DWORD PTR [rbp-0x5c],ecx
  663de5:	mov    rax,QWORD PTR [rbp-0x58]
  663de9:	mov    QWORD PTR [rbp-0x20],rax
  663ded:	mov    rax,QWORD PTR [rbp-0x20]
  663df1:	movzx  eax,BYTE PTR [rax+0x4]
  663df5:	movzx  eax,al
  663df8:	mov    DWORD PTR [rbp-0x30],eax
  663dfb:	mov    rax,QWORD PTR [rbp-0x20]
  663dff:	movzx  eax,BYTE PTR [rax+0x5]
  663e03:	movzx  eax,al
  663e06:	mov    DWORD PTR [rbp-0x2c],eax
  663e09:	mov    rax,QWORD PTR [rbp-0x20]
  663e0d:	movzx  eax,BYTE PTR [rax+0x6]
  663e11:	movzx  eax,al
  663e14:	mov    DWORD PTR [rbp-0x28],eax
  663e17:	mov    rax,QWORD PTR [rbp-0x20]
  663e1b:	movzx  eax,BYTE PTR [rax+0x1]
  663e1f:	movzx  eax,al
  663e22:	mov    DWORD PTR [rbp-0x40],eax
  663e25:	mov    rax,QWORD PTR [rbp-0x20]
  663e29:	movzx  eax,BYTE PTR [rax+0x2]
  663e2d:	movzx  eax,al
  663e30:	mov    DWORD PTR [rbp-0x3c],eax
  663e33:	mov    rax,QWORD PTR [rbp-0x20]
  663e37:	movzx  eax,BYTE PTR [rax+0x3]
  663e3b:	movzx  eax,al
  663e3e:	mov    DWORD PTR [rbp-0x38],eax
  663e41:	mov    rax,QWORD PTR [rip+0x182a680]        # 0x1e8e4c8 ; reloc g_GlobalVariable @ 0x1f67ea0
  663e48:	mov    rax,QWORD PTR [rax+0x12a9e0]
  663e4f:	mov    edx,DWORD PTR [rbp-0x4c]
  663e52:	mov    esi,edx
  663e54:	mov    rdi,rax
  663e57:	call   0x4d4f3c
  663e5c:	mov    QWORD PTR [rbp-0x18],rax
  663e60:	cmp    QWORD PTR [rbp-0x18],0x0
  663e65:	je     0x663e87
  663e67:	mov    rcx,QWORD PTR [rbp-0x40]
  663e6b:	mov    esi,DWORD PTR [rbp-0x38]
  663e6e:	mov    rbx,QWORD PTR [rbp-0x30]
  663e72:	mov    edx,DWORD PTR [rbp-0x28]
  663e75:	mov    rax,QWORD PTR [rbp-0x18]
  663e79:	mov    r8d,esi
  663e7c:	mov    rsi,rbx
  663e7f:	mov    rdi,rax
  663e82:	call   0x4ddd6c
  663e87:	add    rsp,0x58
  663e8b:	pop    rbx
  663e8c:	leave
  663e8d:	ret


# ARCHIVE ENTRY: gs-architecture-static-20261003/evidence/network-func-663e8e.asm
; EH range 0x663e8e..0x6648f8, symbol KProtocolProcess::C2S_NotifyBig(int, unsigned char*, int)
  663e8e:	push   rbp
  663e8f:	mov    rbp,rsp
  663e92:	push   r13
  663e94:	push   r12
  663e96:	push   rbx
  663e97:	sub    rsp,0x208
  663e9e:	mov    QWORD PTR [rbp-0x1e8],rdi
  663ea5:	mov    DWORD PTR [rbp-0x1ec],esi
  663eab:	mov    QWORD PTR [rbp-0x1f8],rdx
  663eb2:	mov    DWORD PTR [rbp-0x1fc],ecx
  663eb8:	mov    rax,QWORD PTR [rbp-0x1f8]
  663ebf:	mov    QWORD PTR [rbp-0xa0],rax
  663ec6:	mov    rax,QWORD PTR [rip+0x182a5fb]        # 0x1e8e4c8 ; reloc g_GlobalVariable @ 0x1f67ea0
  663ecd:	mov    rax,QWORD PTR [rax+0x12a9e0]
  663ed4:	mov    edx,DWORD PTR [rbp-0x1ec]
  663eda:	mov    esi,edx
  663edc:	mov    rdi,rax
  663edf:	call   0x4d4f3c
  663ee4:	mov    QWORD PTR [rbp-0x98],rax
  663eeb:	cmp    QWORD PTR [rbp-0x98],0x0
  663ef3:	je     0x6648ce
  663ef9:	mov    rax,QWORD PTR [rbp-0x98]
  663f00:	mov    edx,DWORD PTR [rax+0x178]
  663f06:	mov    rax,QWORD PTR [rip+0x182a5bb]        # 0x1e8e4c8 ; reloc g_GlobalVariable @ 0x1f67ea0
  663f0d:	mov    rax,QWORD PTR [rax+0x12a9e8]
  663f14:	mov    esi,edx
  663f16:	mov    rdi,rax
  663f19:	call   0x4bb42e
  663f1e:	mov    QWORD PTR [rbp-0x90],rax
  663f25:	cmp    QWORD PTR [rbp-0x90],0x0
  663f2d:	je     0x6648d1
  663f33:	mov    rax,QWORD PTR [rbp-0xa0]
  663f3a:	movzx  eax,BYTE PTR [rax+0x1]
  663f3e:	movzx  eax,al
  663f41:	cmp    eax,0x9
  663f44:	ja     0x664873
  663f4a:	mov    eax,eax
  663f4c:	lea    rdx,[rax*4+0x0]
  663f54:	lea    rax,[rip+0xd46a79]        # 0x13aa9d4
  663f5b:	mov    eax,DWORD PTR [rdx+rax*1]
  663f5e:	movsxd rdx,eax
  663f61:	lea    rax,[rip+0xd46a6c]        # 0x13aa9d4
  663f68:	lea    rax,[rdx+rax*1]
  663f6c:	jmp    rax
  663f6e:	mov    rax,QWORD PTR [rip+0x182a553]        # 0x1e8e4c8 ; reloc g_GlobalVariable @ 0x1f67ea0
  663f75:	movzx  eax,BYTE PTR [rax+0x1309da]
  663f7c:	test   al,al
  663f7e:	je     0x6648d4
  663f84:	mov    edi,0x0
  663f89:	call   0x44b9d8
  663f8e:	mov    QWORD PTR [rbp-0xc8],rax
  663f95:	lea    rax,[rbp-0xc8]
  663f9c:	mov    rdi,rax
  663f9f:	call   0x44b868
  663fa4:	mov    rdx,QWORD PTR [rax]
  663fa7:	mov    QWORD PTR [rbp-0x160],rdx
  663fae:	mov    rdx,QWORD PTR [rax+0x8]
  663fb2:	mov    QWORD PTR [rbp-0x158],rdx
  663fb9:	mov    rdx,QWORD PTR [rax+0x10]
  663fbd:	mov    QWORD PTR [rbp-0x150],rdx
  663fc4:	mov    rdx,QWORD PTR [rax+0x18]
  663fc8:	mov    QWORD PTR [rbp-0x148],rdx
  663fcf:	mov    rdx,QWORD PTR [rax+0x20]
  663fd3:	mov    QWORD PTR [rbp-0x140],rdx
  663fda:	mov    rdx,QWORD PTR [rax+0x28]
  663fde:	mov    QWORD PTR [rbp-0x138],rdx
  663fe5:	mov    rax,QWORD PTR [rax+0x30]
  663fe9:	mov    QWORD PTR [rbp-0x130],rax
  663ff0:	mov    rax,QWORD PTR [rip+0x182a4d1]        # 0x1e8e4c8 ; reloc g_GlobalVariable @ 0x1f67ea0
  663ff7:	lea    rdi,[rax+0x1a2f28]
  663ffe:	call   0x54aff6
  664003:	cmp    rax,0x11
  664007:	seta   al
  66400a:	test   al,al
  66400c:	je     0x664067
  66400e:	mov    rax,QWORD PTR [rip+0x18291ab]        # 0x1e8d1c0 ; reloc g_strTable @ 0x49043e0
  664015:	lea    rax,[rax+0x99600]
  66401c:	mov    rdi,rax
  66401f:	call   0x44b3d8
  664024:	mov    r13d,eax
  664027:	mov    rax,QWORD PTR [rip+0x1829192]        # 0x1e8d1c0 ; reloc g_strTable @ 0x49043e0
  66402e:	lea    r12,[rax+0x99600]
  664035:	mov    rax,QWORD PTR [rip+0x1829184]        # 0x1e8d1c0 ; reloc g_strTable @ 0x49043e0
  66403c:	lea    rbx,[rax+0x5c400]
  664043:	mov    rax,QWORD PTR [rbp-0x98]
  66404a:	mov    rdi,rax
  66404d:	call   0x4dcef4
  664052:	mov    ecx,r13d
  664055:	mov    rdx,r12
  664058:	mov    rsi,rbx
  66405b:	mov    edi,eax
  66405d:	call   0x703d6c
  664062:	jmp    0x6648ea
  664067:	mov    rax,QWORD PTR [rbp-0x98]
  66406e:	mov    eax,DWORD PTR [rax+0x2d8]
  664074:	test   eax,eax
  664076:	jne    0x664092
  664078:	mov    rax,QWORD PTR [rbp-0x98]
  66407f:	add    rax,0x2e0
  664085:	mov    rdi,rax
  664088:	call   0x672a0a
  66408d:	test   rax,rax
  664090:	je     0x664099
  664092:	mov    eax,0x1
  664097:	jmp    0x66409e
  664099:	mov    eax,0x0
  66409e:	test   al,al
  6640a0:	je     0x6640c7
  6640a2:	mov    rax,QWORD PTR [rbp-0x98]
  6640a9:	lea    rdx,[rax+0x2e0]
  6640b0:	mov    rax,QWORD PTR [rbp-0xa0]
  6640b7:	mov    rsi,rax
  6640ba:	mov    rdi,rdx
  6640bd:	call   0x672a44
  6640c2:	jmp    0x6648ea
  6640c7:	mov    rax,QWORD PTR [rbp-0xa0]
  6640ce:	movzx  eax,BYTE PTR [rax+0x2]
  6640d2:	movzx  eax,al
  6640d5:	mov    DWORD PTR [rbp-0x84],eax
  6640db:	mov    rax,QWORD PTR [rbp-0xa0]
  6640e2:	movzx  eax,BYTE PTR [rax+0x3]
  6640e6:	movzx  eax,al
  6640e9:	mov    DWORD PTR [rbp-0x80],eax
  6640ec:	mov    rax,QWORD PTR [rbp-0xa0]
  6640f3:	movzx  eax,WORD PTR [rax+0x4]
  6640f7:	movzx  eax,ax
  6640fa:	mov    DWORD PTR [rbp-0x7c],eax
  6640fd:	mov    rax,QWORD PTR [rbp-0xa0]
  664104:	mov    eax,DWORD PTR [rax+0x6]
  664107:	mov    DWORD PTR [rbp-0x78],eax
  66410a:	mov    esi,DWORD PTR [rbp-0x78]
  66410d:	mov    ebx,DWORD PTR [rbp-0x7c]
  664110:	mov    ecx,DWORD PTR [rbp-0x80]
  664113:	mov    edx,DWORD PTR [rbp-0x84]
  664119:	mov    rax,QWORD PTR [rbp-0x98]
  664120:	mov    r9d,esi
  664123:	mov    r8d,ebx
  664126:	mov    rsi,rax
  664129:	mov    rax,QWORD PTR [rip+0x182a398]        # 0x1e8e4c8 ; reloc g_GlobalVariable @ 0x1f67ea0
  664130:	lea    rdi,[rax+0x1309e8]
  664137:	call   0x97ad4a
  66413c:	jmp    0x6648ea
  664141:	mov    rax,QWORD PTR [rbp-0xa0]
  664148:	mov    ecx,DWORD PTR [rax+0x6]
  66414b:	mov    rax,QWORD PTR [rbp-0xa0]
  664152:	mov    eax,DWORD PTR [rax+0x2]
  664155:	mov    edx,DWORD PTR [rbp-0x1ec]
  66415b:	mov    esi,eax
  66415d:	mov    rax,QWORD PTR [rip+0x1828884]        # 0x1e8c9e8 ; reloc g_GlobalFunction @ 0x210aec0
  664164:	lea    rdi,[rax+0x3424]
  66416b:	call   0x73de40
  664170:	jmp    0x6648ea
  664175:	mov    rax,QWORD PTR [rbp-0xa0]
  66417c:	mov    eax,DWORD PTR [rax+0x2]
  66417f:	mov    rdx,QWORD PTR [rbp-0x98]
  664186:	add    rdx,0x3a8
  66418d:	mov    esi,eax
  66418f:	mov    rdi,rdx
  664192:	call   0x765e16
  664197:	mov    DWORD PTR [rbp-0x74],eax
  66419a:	cmp    DWORD PTR [rbp-0x74],0x0
  66419e:	jle    0x6648d7
  6641a4:	mov    rax,QWORD PTR [rbp-0xa0]
  6641ab:	mov    eax,DWORD PTR [rax+0x6]
  6641ae:	shr    eax,0x18
  6641b1:	mov    DWORD PTR [rbp-0x70],eax
  6641b4:	mov    rax,QWORD PTR [rbp-0xa0]
  6641bb:	mov    eax,DWORD PTR [rax+0x6]
  6641be:	shr    eax,0x10
  6641c1:	and    eax,0xff
  6641c6:	mov    DWORD PTR [rbp-0x6c],eax
  6641c9:	mov    rax,QWORD PTR [rbp-0xa0]
  6641d0:	mov    eax,DWORD PTR [rax+0x6]
  6641d3:	and    eax,0xffff
  6641d8:	mov    DWORD PTR [rbp-0x68],eax
  6641db:	mov    eax,DWORD PTR [rbp-0x74]
  6641de:	mov    rcx,QWORD PTR [rbp-0x98]
  6641e5:	movsxd rdx,eax
  6641e8:	mov    rax,rdx
  6641eb:	shl    rax,0x2
  6641ef:	add    rax,rdx
  6641f2:	shl    rax,0x2
  6641f6:	lea    rax,[rcx+rax*1]
  6641fa:	add    rax,0x640
  664200:	mov    ebx,DWORD PTR [rax+0x10]
  664203:	mov    esi,DWORD PTR [rbp-0x68]
  664206:	mov    ecx,DWORD PTR [rbp-0x6c]
  664209:	mov    edx,DWORD PTR [rbp-0x70]
  66420c:	mov    rax,QWORD PTR [rbp-0x98]
  664213:	mov    r8d,esi
  664216:	mov    esi,ebx
  664218:	mov    rdi,rax
  66421b:	call   0xb2f2f8
  664220:	jmp    0x6648ea
  664225:	mov    rax,QWORD PTR [rbp-0xa0]
  66422c:	mov    eax,DWORD PTR [rax+0x2]
  66422f:	shr    eax,0x14
  664232:	mov    DWORD PTR [rbp-0x64],eax
  664235:	mov    rax,QWORD PTR [rbp-0xa0]
  66423c:	mov    eax,DWORD PTR [rax+0x2]
  66423f:	and    eax,0xfffff
  664244:	mov    DWORD PTR [rbp-0xcc],eax
  66424a:	mov    rax,QWORD PTR [rbp-0xa0]
  664251:	mov    eax,DWORD PTR [rax+0x6]
  664254:	and    eax,0xffff
  664259:	mov    DWORD PTR [rbp-0x60],eax
  66425c:	mov    rax,QWORD PTR [rbp-0xa0]
  664263:	mov    eax,DWORD PTR [rax+0x6]
  664266:	shr    eax,0x10
  664269:	mov    DWORD PTR [rbp-0x5c],eax
  66426c:	call   0xb76e24
  664271:	mov    edx,DWORD PTR [rbp-0x64]
  664274:	mov    esi,edx
  664276:	mov    rdi,rax
  664279:	call   0xb78256
  66427e:	mov    QWORD PTR [rbp-0x58],rax
  664282:	cmp    QWORD PTR [rbp-0x58],0x0
  664287:	je     0x6642dd
  664289:	mov    rax,QWORD PTR [rbp-0x58]
  66428d:	mov    rdi,rax
  664290:	call   0x672ae4
  664295:	mov    QWORD PTR [rbp-0xc0],rax
  66429c:	lea    rdx,[rbp-0xcc]
  6642a3:	mov    rax,QWORD PTR [rbp-0x58]
  6642a7:	mov    rsi,rdx
  6642aa:	mov    rdi,rax
  6642ad:	call   0x672abe
  6642b2:	mov    QWORD PTR [rbp-0xb0],rax
  6642b9:	lea    rdx,[rbp-0xc0]
  6642c0:	lea    rax,[rbp-0xb0]
  6642c7:	mov    rsi,rdx
  6642ca:	mov    rdi,rax
  6642cd:	call   0x672afe
  6642d2:	test   al,al
  6642d4:	je     0x6642dd
  6642d6:	mov    eax,0x1
  6642db:	jmp    0x6642e2
  6642dd:	mov    eax,0x0
  6642e2:	test   al,al
  6642e4:	je     0x664349
  6642e6:	mov    ebx,DWORD PTR [rbp-0xcc]
  6642ec:	lea    rdi,[rip+0xd4651d]        # 0x13aa810 ; '\\script\\equip_shop\\equip_shop.lua'
  6642f3:	call   0xf5680b
  6642f8:	mov    edx,eax
  6642fa:	mov    rax,QWORD PTR [rbp-0x90]
  664301:	mov    ecx,DWORD PTR [rbp-0x5c]
  664304:	mov    DWORD PTR [rsp+0x18],ecx
  664308:	mov    ecx,DWORD PTR [rbp-0x60]
  66430b:	mov    DWORD PTR [rsp+0x10],ecx
  66430f:	mov    DWORD PTR [rsp+0x8],ebx
  664313:	mov    ecx,DWORD PTR [rbp-0x64]
  664316:	mov    DWORD PTR [rsp],ecx
  664319:	lea    r9,[rip+0xd46512]        # 0x13aa832 ; 'dddd'
  664320:	mov    r8d,0x0
  664326:	lea    rcx,[rip+0xd4650a]        # 0x13aa837 ; 'OnExchange'
  66432d:	mov    rsi,rax
  664330:	mov    rax,QWORD PTR [rip+0x18286b1]        # 0x1e8c9e8 ; reloc g_GlobalFunction @ 0x210aec0
  664337:	mov    rdi,rax
  66433a:	mov    eax,0x0
  66433f:	call   0x4b223a
  664344:	jmp    0x6648ea
  664349:	mov    eax,DWORD PTR [rbp-0x64]
  66434c:	imul   edx,eax,0x186a0
  664352:	mov    eax,DWORD PTR [rbp-0xcc]
  664358:	lea    eax,[rdx+rax*1]
  66435b:	mov    DWORD PTR [rbp-0x4c],eax
  66435e:	call   0xc8d948
  664363:	mov    ecx,DWORD PTR [rbp-0x4c]
  664366:	mov    rdx,QWORD PTR [rbp-0x98]
  66436d:	mov    DWORD PTR [rsp+0x8],0x0
  664375:	mov    QWORD PTR [rsp],0x0
  66437d:	mov    r9d,0x0
  664383:	mov    r8d,ecx
  664386:	mov    rcx,rdx
  664389:	lea    rdx,[rip+0xd464b2]        # 0x13aa842 ; 'equipshop_cheat'
  664390:	mov    esi,0xe
  664395:	mov    rdi,rax
  664398:	call   0xc8da2a
  66439d:	cmp    QWORD PTR [rbp-0x98],0x0
  6643a5:	je     0x6648da
  6643ab:	mov    rax,QWORD PTR [rbp-0x98]
  6643b2:	mov    eax,DWORD PTR [rax+0x2fc]
  6643b8:	test   eax,eax
  6643ba:	js     0x6648dd
  6643c0:	mov    rax,QWORD PTR [rbp-0x98]
  6643c7:	mov    eax,DWORD PTR [rax+0x2fc]
  6643cd:	mov    ecx,0x0
  6643d2:	mov    edx,0x20
  6643d7:	mov    esi,eax
  6643d9:	mov    rax,QWORD PTR [rip+0x1828608]        # 0x1e8c9e8 ; reloc g_GlobalFunction @ 0x210aec0
  6643e0:	lea    rdi,[rax+0x2950]
  6643e7:	call   0x64f77a
  6643ec:	jmp    0x6648ea
  6643f1:	mov    rax,QWORD PTR [rbp-0xa0]
  6643f8:	mov    eax,DWORD PTR [rax+0x6]
  6643fb:	mov    edx,eax
  6643fd:	mov    rax,QWORD PTR [rbp-0xa0]
  664404:	mov    eax,DWORD PTR [rax+0x2]
  664407:	mov    rcx,QWORD PTR [rbp-0x98]
  66440e:	add    rcx,0x91158
  664415:	mov    esi,eax
  664417:	mov    rdi,rcx
  66441a:	call   0xb8d760
  66441f:	jmp    0x6648ea
  664424:	mov    rax,QWORD PTR [rbp-0xa0]
  66442b:	movzx  eax,WORD PTR [rax+0x2]
  66442f:	movzx  ebx,ax
  664432:	call   0x7e6cd4
  664437:	mov    esi,ebx
  664439:	mov    rdi,rax
  66443c:	call   0x7e707c
  664441:	test   eax,eax
  664443:	setne  al
  664446:	test   al,al
  664448:	je     0x664490
  66444a:	mov    rax,QWORD PTR [rbp-0xa0]
  664451:	movzx  eax,WORD PTR [rax+0x4]
  664455:	movzx  ecx,ax
  664458:	mov    rax,QWORD PTR [rbp-0xa0]
  66445f:	mov    eax,DWORD PTR [rax+0x6]
  664462:	mov    edx,eax
  664464:	mov    rax,QWORD PTR [rbp-0xa0]
  66446b:	movzx  eax,WORD PTR [rax+0x2]
  66446f:	movzx  ebx,ax
  664472:	mov    rax,QWORD PTR [rbp-0x98]
  664479:	mov    r8d,ecx
  66447c:	mov    ecx,0x0
  664481:	mov    esi,ebx
  664483:	mov    rdi,rax
  664486:	call   0x4e76e0
  66448b:	jmp    0x6648ea
  664490:	lea    rbx,[rbp-0x160]
  664497:	mov    eax,0x0
  66449c:	mov    edx,0x10
  6644a1:	mov    rdi,rbx
  6644a4:	mov    rcx,rdx
  6644a7:	rep stos QWORD PTR es:[rdi],rax
  6644aa:	lea    rbx,[rbp-0x1e0]
  6644b1:	mov    eax,0x0
  6644b6:	mov    edx,0x10
  6644bb:	mov    rdi,rbx
  6644be:	mov    rcx,rdx
  6644c1:	rep stos QWORD PTR es:[rdi],rax
  6644c4:	cmp    QWORD PTR [rbp-0x98],0x0
  6644cc:	je     0x66453d
  6644ce:	mov    rax,QWORD PTR [rbp-0x98]
  6644d5:	lea    rcx,[rax+0x380]
  6644dc:	lea    rax,[rbp-0x160]
  6644e3:	mov    edx,0x80
  6644e8:	mov    rsi,rcx
  6644eb:	mov    rdi,rax
  6644ee:	call   0x44b008
  6644f3:	mov    BYTE PTR [rbp-0xe1],0x0
  6644fa:	mov    rax,QWORD PTR [rbp-0x98]
  664501:	mov    rdi,rax
  664504:	call   0x4e3452
  664509:	mov    QWORD PTR [rbp-0x48],rax
  66450d:	cmp    QWORD PTR [rbp-0x48],0x0
  664512:	je     0x66453d
  664514:	mov    rax,QWORD PTR [rbp-0x48]
  664518:	lea    rcx,[rax+0xac]
  66451f:	lea    rax,[rbp-0x1e0]
  664526:	mov    edx,0x80
  66452b:	mov    rsi,rcx
  66452e:	mov    rdi,rax
  664531:	call   0x44b008
  664536:	mov    BYTE PTR [rbp-0x161],0x0
  66453d:	mov    rax,QWORD PTR [rbp-0xa0]
  664544:	movzx  eax,WORD PTR [rax+0x4]
  664548:	movzx  ebx,ax
  66454b:	mov    rax,QWORD PTR [rbp-0xa0]
  664552:	movzx  eax,WORD PTR [rax+0x2]
  664556:	movzx  ecx,ax
  664559:	lea    rdx,[rbp-0x1e0]
  664560:	lea    rax,[rbp-0x160]
  664567:	mov    r9d,ebx
  66456a:	mov    r8d,ecx
  66456d:	mov    rcx,rdx
  664570:	mov    rdx,rax
  664573:	lea    rsi,[rip+0xd462de]        # 0x13aa858 ; 'Account=%s, Role=%s, client attempt to modify task[%d] to [%d], authorize denied'
  66457a:	mov    edi,0x6
  66457f:	mov    eax,0x0
  664584:	call   0xf6029c
  664589:	jmp    0x6648ea
  66458e:	mov    rax,QWORD PTR [rip+0x1829f33]        # 0x1e8e4c8 ; reloc g_GlobalVariable @ 0x1f67ea0
  664595:	mov    eax,DWORD PTR [rax+0x4]
  664598:	test   eax,eax
  66459a:	jne    0x6648e0
  6645a0:	mov    rax,QWORD PTR [rbp-0xa0]
  6645a7:	mov    eax,DWORD PTR [rax+0x2]
  6645aa:	mov    DWORD PTR [rbp-0x40],eax
  6645ad:	mov    rax,QWORD PTR [rbp-0xa0]
  6645b4:	mov    eax,DWORD PTR [rax+0x6]
  6645b7:	mov    DWORD PTR [rbp-0x3c],eax
  6645ba:	mov    edi,0x0
  6645bf:	call   0x44b9d8
  6645c4:	mov    eax,eax
  6645c6:	mov    QWORD PTR [rbp-0xd8],rax
  6645cd:	lea    rax,[rbp-0xd8]
  6645d4:	mov    rdi,rax
  6645d7:	call   0x44b868
  6645dc:	mov    QWORD PTR [rbp-0x38],rax
  6645e0:	mov    rax,QWORD PTR [rbp-0x38]
  6645e4:	mov    eax,DWORD PTR [rax+0xc]
  6645e7:	cmp    eax,DWORD PTR [rbp-0x3c]
  6645ea:	jne    0x6648e3
  6645f0:	mov    rax,QWORD PTR [rbp-0x98]
  6645f7:	add    rax,0x68f8
  6645fd:	mov    esi,0xc9e
  664602:	mov    rdi,rax
  664605:	call   0x7e61e2
  66460a:	mov    DWORD PTR [rbp-0x2c],eax
  66460d:	mov    eax,DWORD PTR [rbp-0x3c]
  664610:	sub    eax,0x1
  664613:	mov    edx,DWORD PTR [rbp-0x2c]
  664616:	mov    ebx,edx
  664618:	mov    ecx,eax
  66461a:	sar    ebx,cl
  66461c:	mov    eax,ebx
  66461e:	and    eax,0x1
  664621:	test   al,al
  664623:	jne    0x6648e6
  664629:	mov    eax,DWORD PTR [rbp-0x3c]
  66462c:	sub    eax,0x1
  66462f:	mov    edx,0x1
  664634:	mov    ebx,edx
  664636:	mov    ecx,eax
  664638:	shl    ebx,cl
  66463a:	mov    eax,ebx
  66463c:	or     eax,DWORD PTR [rbp-0x2c]
  66463f:	cmp    eax,DWORD PTR [rbp-0x40]
  664642:	jne    0x6648e9
  664648:	mov    rax,QWORD PTR [rbp-0x98]
  66464f:	lea    rbx,[rax+0x68f8]
  664656:	mov    eax,DWORD PTR [rbp-0x40]
  664659:	mov    r8d,0x17
  66465f:	mov    ecx,0x1
  664664:	mov    edx,eax
  664666:	mov    esi,0xc9e
  66466b:	mov    rdi,rbx
  66466e:	call   0x7e6212
  664673:	mov    rax,QWORD PTR [rbp-0x98]
  66467a:	mov    eax,DWORD PTR [rax+0x2fc]
  664680:	mov    ecx,0x0
  664685:	mov    edx,0x47
  66468a:	mov    esi,eax
  66468c:	mov    rax,QWORD PTR [rip+0x1828355]        # 0x1e8c9e8 ; reloc g_GlobalFunction @ 0x210aec0
  664693:	lea    rdi,[rax+0x2950]
  66469a:	call   0x64f77a
  66469f:	lea    rdi,[rip+0xd4620a]        # 0x13aa8b0 ; '\\settings\\static_script\\global\\daliy_reg_award.lua'
  6646a6:	call   0xf5680b
  6646ab:	mov    edx,eax
  6646ad:	mov    rax,QWORD PTR [rbp-0x98]
  6646b4:	mov    ecx,DWORD PTR [rbp-0x3c]
  6646b7:	mov    DWORD PTR [rsp],ecx
  6646ba:	lea    r9,[rip+0xd46222]        # 0x13aa8e3 ; 'd'
  6646c1:	mov    r8d,0x0
  6646c7:	lea    rcx,[rip+0xd46217]        # 0x13aa8e5 ; 'dra_daily_register'
  6646ce:	mov    rsi,rax
  6646d1:	mov    rax,QWORD PTR [rip+0x1828310]        # 0x1e8c9e8 ; reloc g_GlobalFunction @ 0x210aec0
  6646d8:	mov    rdi,rax
  6646db:	mov    eax,0x0
  6646e0:	call   0x4b223a
  6646e5:	jmp    0x6648ea
  6646ea:	mov    rax,QWORD PTR [rbp-0xa0]
  6646f1:	mov    ebx,DWORD PTR [rax+0x2]
  6646f4:	call   0xbb209c
  6646f9:	mov    esi,ebx
  6646fb:	mov    rdi,rax
  6646fe:	call   0xbb2684
  664703:	mov    QWORD PTR [rbp-0x28],rax
  664707:	cmp    QWORD PTR [rbp-0x28],0x0
  66470c:	je     0x66473e
  66470e:	mov    rax,QWORD PTR [rbp-0x28]
  664712:	mov    rax,QWORD PTR [rax]
  664715:	add    rax,0x20
  664719:	mov    rax,QWORD PTR [rax]
  66471c:	mov    rdx,QWORD PTR [rbp-0xa0]
  664723:	mov    edx,DWORD PTR [rdx+0x6]
  664726:	mov    rbx,QWORD PTR [rbp-0x98]
  66472d:	mov    rcx,QWORD PTR [rbp-0x28]
  664731:	mov    rsi,rbx
  664734:	mov    rdi,rcx
  664737:	call   rax
  664739:	jmp    0x6648ea
  66473e:	mov    rax,QWORD PTR [rbp-0xa0]
  664745:	mov    eax,DWORD PTR [rax+0x2]
  664748:	mov    edx,eax
  66474a:	lea    rsi,[rip+0xd461a7]        # 0x13aa8f8 ; 'Error common enhance type %d'
  664751:	mov    edi,0x3
  664756:	mov    eax,0x0
  66475b:	call   0xf6029c
  664760:	jmp    0x6648ea
  664765:	mov    rax,QWORD PTR [rbp-0xa0]
  66476c:	mov    eax,DWORD PTR [rax+0x6]
  66476f:	mov    r12d,eax
  664772:	mov    rax,QWORD PTR [rbp-0xa0]
  664779:	mov    eax,DWORD PTR [rax+0x2]
  66477c:	mov    ebx,eax
  66477e:	lea    rdi,[rip+0xd46193]        # 0x13aa918 ; '\\script\\function\\invite_code\\ic_head.lua'
  664785:	call   0xf5680b
  66478a:	mov    edx,eax
  66478c:	mov    rax,QWORD PTR [rbp-0x98]
  664793:	mov    DWORD PTR [rsp+0x8],r12d
  664798:	mov    DWORD PTR [rsp],ebx
  66479b:	lea    r9,[rip+0xd4619f]        # 0x13aa941 ; 'dd'
  6647a2:	mov    r8d,0x0
  6647a8:	lea    rcx,[rip+0xd46195]        # 0x13aa944 ; 'GetInviteAward'
  6647af:	mov    rsi,rax
  6647b2:	mov    rax,QWORD PTR [rip+0x182822f]        # 0x1e8c9e8 ; reloc g_GlobalFunction @ 0x210aec0
  6647b9:	mov    rdi,rax
  6647bc:	mov    eax,0x0
  6647c1:	call   0x4b223a
  6647c6:	jmp    0x6648ea
  6647cb:	mov    rax,QWORD PTR [rbp-0xa0]
  6647d2:	mov    eax,DWORD PTR [rax+0x6]
  6647d5:	mov    r12d,eax
  6647d8:	mov    rax,QWORD PTR [rbp-0xa0]
  6647df:	mov    eax,DWORD PTR [rax+0x2]
  6647e2:	mov    ebx,eax
  6647e4:	lea    rdi,[rip+0xd4616d]        # 0x13aa958 ; '\\script\\isolate\\online_activites\\monthly_goals\\mg_head.lua'
  6647eb:	call   0xf5680b
  6647f0:	mov    edx,eax
  6647f2:	mov    rax,QWORD PTR [rbp-0x98]
  6647f9:	mov    DWORD PTR [rsp+0x8],r12d
  6647fe:	mov    DWORD PTR [rsp],ebx
  664801:	lea    r9,[rip+0xd46139]        # 0x13aa941 ; 'dd'
  664808:	mov    r8d,0x1
  66480e:	lea    rcx,[rip+0xd4617e]        # 0x13aa993 ; 'mg_GetTaskAward'
  664815:	mov    rsi,rax
  664818:	mov    rax,QWORD PTR [rip+0x18281c9]        # 0x1e8c9e8 ; reloc g_GlobalFunction @ 0x210aec0
  66481f:	mov    rdi,rax
  664822:	mov    eax,0x0
  664827:	call   0x4b223a
  66482c:	mov    rax,QWORD PTR [rbp-0x90]
  664833:	mov    eax,DWORD PTR [rax+0x1110]
  664839:	mov    ecx,eax
  66483b:	mov    rax,QWORD PTR [rbp-0xa0]
  664842:	mov    edx,DWORD PTR [rax+0x2]
  664845:	mov    rax,QWORD PTR [rbp-0x98]
  66484c:	mov    eax,DWORD PTR [rax+0x2fc]
  664852:	mov    r8d,ecx
  664855:	mov    ecx,edx
  664857:	mov    edx,0x1e
  66485c:	mov    esi,eax
  66485e:	mov    rax,QWORD PTR [rip+0x1828183]        # 0x1e8c9e8 ; reloc g_GlobalFunction @ 0x210aec0
  664865:	lea    rdi,[rax+0x2950]
  66486c:	call   0x64f7de
  664871:	jmp    0x6648ea
  664873:	mov    rax,QWORD PTR [rbp-0xa0]
  66487a:	mov    eax,DWORD PTR [rax+0x6]
  66487d:	mov    rdx,QWORD PTR [rbp-0xa0]
  664884:	mov    ebx,DWORD PTR [rdx+0x2]
  664887:	mov    rdx,QWORD PTR [rbp-0xa0]
  66488e:	movzx  edx,BYTE PTR [rdx+0x1]
  664892:	movzx  ecx,dl
  664895:	mov    rdx,QWORD PTR [rbp-0x98]
  66489c:	add    rdx,0x380
  6648a3:	mov    DWORD PTR [rsp],eax
  6648a6:	mov    r9d,ebx
  6648a9:	mov    r8d,ecx
  6648ac:	mov    rcx,rdx
  6648af:	lea    rdx,[rip+0xd486c5]        # 0x13acf7b ; 'C2S_NotifyBig'
  6648b6:	lea    rsi,[rip+0xd460eb]        # 0x13aa9a8 ; '[net cheat]%s acc=%s invalid type %d %u %u'
  6648bd:	mov    edi,0x1000003
  6648c2:	mov    eax,0x0
  6648c7:	call   0xf6029c
  6648cc:	jmp    0x6648ea
  6648ce:	nop
  6648cf:	jmp    0x6648ea
  6648d1:	nop
  6648d2:	jmp    0x6648ea
  6648d4:	nop
  6648d5:	jmp    0x6648ea
  6648d7:	nop
  6648d8:	jmp    0x6648ea
  6648da:	nop
  6648db:	jmp    0x6648ea
  6648dd:	nop
  6648de:	jmp    0x6648ea
  6648e0:	nop
  6648e1:	jmp    0x6648ea
  6648e3:	nop
  6648e4:	jmp    0x6648ea
  6648e6:	nop
  6648e7:	jmp    0x6648ea
  6648e9:	nop
  6648ea:	add    rsp,0x208
  6648f1:	pop    rbx
  6648f2:	pop    r12
  6648f4:	pop    r13
  6648f6:	leave
  6648f7:	ret


# ARCHIVE ENTRY: gs-architecture-static-20261003/evidence/network-func-6648f8.asm
; EH range 0x6648f8..0x668140, symbol KProtocolProcess::C2S_Notify(int, unsigned char*, int)
  6648f8:	push   rbp
  6648f9:	mov    rbp,rsp
  6648fc:	push   r14
  6648fe:	push   r13
  664900:	push   r12
  664902:	push   rbx
  664903:	sub    rsp,0x880
  66490a:	mov    QWORD PTR [rbp-0x858],rdi
  664911:	mov    DWORD PTR [rbp-0x85c],esi
  664917:	mov    QWORD PTR [rbp-0x868],rdx
  66491e:	mov    DWORD PTR [rbp-0x86c],ecx
  664924:	mov    rax,QWORD PTR [rbp-0x868]
  66492b:	mov    QWORD PTR [rbp-0x238],rax
  664932:	cmp    DWORD PTR [rbp-0x85c],0x0
  664939:	jg     0x66495d
  66493b:	mov    rax,QWORD PTR [rbp-0x238]
  664942:	movzx  eax,BYTE PTR [rax+0x1]
  664946:	test   al,al
  664948:	je     0x66495d
  66494a:	mov    rax,QWORD PTR [rbp-0x238]
  664951:	movzx  eax,BYTE PTR [rax+0x1]
  664955:	cmp    al,0x8
  664957:	jne    0x667fff
  66495d:	mov    rax,QWORD PTR [rip+0x1829b64]        # 0x1e8e4c8 ; reloc g_GlobalVariable @ 0x1f67ea0
  664964:	mov    rax,QWORD PTR [rax+0x12a9e0]
  66496b:	mov    edx,DWORD PTR [rbp-0x85c]
  664971:	mov    esi,edx
  664973:	mov    rdi,rax
  664976:	call   0x4d4f3c
  66497b:	mov    QWORD PTR [rbp-0x230],rax
  664982:	cmp    QWORD PTR [rbp-0x230],0x0
  66498a:	je     0x668005
  664990:	mov    rax,QWORD PTR [rbp-0x230]
  664997:	mov    edx,DWORD PTR [rax+0x178]
  66499d:	mov    rax,QWORD PTR [rip+0x1829b24]        # 0x1e8e4c8 ; reloc g_GlobalVariable @ 0x1f67ea0
  6649a4:	mov    rax,QWORD PTR [rax+0x12a9e8]
  6649ab:	mov    esi,edx
  6649ad:	mov    rdi,rax
  6649b0:	call   0x4bb42e
  6649b5:	mov    QWORD PTR [rbp-0x228],rax
  6649bc:	cmp    QWORD PTR [rbp-0x228],0x0
  6649c4:	je     0x66800b
  6649ca:	mov    rax,QWORD PTR [rbp-0x238]
  6649d1:	movzx  eax,BYTE PTR [rax+0x1]
  6649d5:	movzx  eax,al
  6649d8:	cmp    eax,0x6e
  6649db:	ja     0x667faf
  6649e1:	mov    eax,eax
  6649e3:	lea    rdx,[rax*4+0x0]
  6649eb:	lea    rax,[rip+0xd466ce]        # 0x13ab0c0
  6649f2:	mov    eax,DWORD PTR [rdx+rax*1]
  6649f5:	movsxd rdx,eax
  6649f8:	lea    rax,[rip+0xd466c1]        # 0x13ab0c0
  6649ff:	lea    rax,[rdx+rax*1]
  664a03:	jmp    rax
  664a05:	cmp    DWORD PTR [rbp-0x85c],0x0
  664a0c:	jns    0x664ae7
  664a12:	mov    DWORD PTR [rbp-0x204],0x0
  664a1c:	mov    eax,DWORD PTR [rbp-0x85c]
  664a22:	mov    edx,eax
  664a24:	neg    edx
  664a26:	mov    rax,QWORD PTR [rip+0x1829a9b]        # 0x1e8e4c8 ; reloc g_GlobalVariable @ 0x1f67ea0
  664a2d:	mov    rax,QWORD PTR [rax+0x1307a8]
  664a34:	mov    esi,edx
  664a36:	mov    rdi,rax
  664a39:	call   0x4d53e0
  664a3e:	mov    QWORD PTR [rbp-0x200],rax
  664a45:	mov    rax,QWORD PTR [rbp-0x238]
  664a4c:	mov    ecx,DWORD PTR [rax+0x2]
  664a4f:	mov    rax,QWORD PTR [rbp-0x200]
  664a56:	mov    edx,DWORD PTR [rax+0x7c]
  664a59:	mov    rax,QWORD PTR [rbp-0x200]
  664a60:	mov    eax,DWORD PTR [rax+0x74]
  664a63:	mov    esi,eax
  664a65:	mov    rax,QWORD PTR [rip+0x1827f7c]        # 0x1e8c9e8 ; reloc g_GlobalFunction @ 0x210aec0
  664a6c:	lea    rdi,[rax+0x3420]
  664a73:	call   0x64140a
  664a78:	mov    DWORD PTR [rbp-0x204],eax
  664a7e:	cmp    DWORD PTR [rbp-0x204],0x0
  664a85:	jle    0x668017
  664a8b:	mov    rax,QWORD PTR [rip+0x1829a36]        # 0x1e8e4c8 ; reloc g_GlobalVariable @ 0x1f67ea0
  664a92:	mov    rax,QWORD PTR [rax+0x12a9e8]
  664a99:	mov    edx,DWORD PTR [rbp-0x204]
  664a9f:	mov    esi,edx
  664aa1:	mov    rdi,rax
  664aa4:	call   0x4bb42e
  664aa9:	mov    QWORD PTR [rbp-0x1f8],rax
  664ab0:	cmp    QWORD PTR [rbp-0x1f8],0x0
  664ab8:	je     0x66801d
  664abe:	mov    rax,QWORD PTR [rbp-0x1f8]
  664ac5:	mov    rdx,QWORD PTR [rbp-0x200]
  664acc:	mov    rsi,rax
  664acf:	mov    rax,QWORD PTR [rip+0x1827f12]        # 0x1e8c9e8 ; reloc g_GlobalFunction @ 0x210aec0
  664ad6:	lea    rdi,[rax+0x2950]
  664add:	call   0x64a10a
  664ae2:	jmp    0x66812f
  664ae7:	mov    rax,QWORD PTR [rbp-0x230]
  664aee:	mov    rdi,rax
  664af1:	call   0x4e3452
  664af6:	mov    QWORD PTR [rbp-0x210],rax
  664afd:	mov    rax,QWORD PTR [rbp-0x238]
  664b04:	mov    eax,DWORD PTR [rax+0x2]
  664b07:	mov    esi,eax
  664b09:	mov    rax,QWORD PTR [rip+0x18299b8]        # 0x1e8e4c8 ; reloc g_GlobalVariable @ 0x1f67ea0
  664b10:	lea    rdi,[rax+0x28]
  664b14:	call   0x4cde1e
  664b19:	mov    DWORD PTR [rbp-0x21c],eax
  664b1f:	cmp    DWORD PTR [rbp-0x21c],0x0
  664b26:	jle    0x668023
  664b2c:	mov    rax,QWORD PTR [rip+0x1829995]        # 0x1e8e4c8 ; reloc g_GlobalVariable @ 0x1f67ea0
  664b33:	mov    rax,QWORD PTR [rax+0x12a9e8]
  664b3a:	mov    edx,DWORD PTR [rbp-0x21c]
  664b40:	mov    esi,edx
  664b42:	mov    rdi,rax
  664b45:	call   0x4bb42e
  664b4a:	mov    QWORD PTR [rbp-0x218],rax
  664b51:	cmp    QWORD PTR [rbp-0x218],0x0
  664b59:	je     0x668029
  664b5f:	mov    rax,QWORD PTR [rbp-0x218]
  664b66:	mov    rdi,rax
  664b69:	call   0x5d0c1a
  664b6e:	test   eax,eax
  664b70:	setne  al
  664b73:	test   al,al
  664b75:	je     0x664b9d
  664b77:	mov    rdx,QWORD PTR [rbp-0x228]
  664b7e:	mov    rax,QWORD PTR [rbp-0x218]
  664b85:	mov    rsi,rdx
  664b88:	mov    rdi,rax
  664b8b:	call   0x5d0dfc
  664b90:	test   eax,eax
  664b92:	setne  al
  664b95:	test   al,al
  664b97:	jne    0x66802f
  664b9d:	mov    rax,QWORD PTR [rbp-0x218]
  664ba4:	mov    rdx,QWORD PTR [rbp-0x230]
  664bab:	mov    rsi,rax
  664bae:	mov    rax,QWORD PTR [rip+0x1827e33]        # 0x1e8c9e8 ; reloc g_GlobalFunction @ 0x210aec0
  664bb5:	lea    rdi,[rax+0x2950]
  664bbc:	call   0x6495a0
  664bc1:	mov    rax,QWORD PTR [rbp-0x218]
  664bc8:	lea    rdx,[rax+0x1c0]
  664bcf:	mov    rax,QWORD PTR [rbp-0x230]
  664bd6:	mov    rsi,rax
  664bd9:	mov    rdi,rdx
  664bdc:	call   0x60ce14
  664be1:	mov    rax,QWORD PTR [rbp-0x218]
  664be8:	mov    rdi,rax
  664beb:	call   0x5ffb94
  664bf0:	mov    QWORD PTR [rbp-0x1f0],rax
  664bf7:	cmp    QWORD PTR [rbp-0x1f0],0x0
  664bff:	je     0x668035
  664c05:	mov    rax,QWORD PTR [rbp-0x1f0]
  664c0c:	lea    rdx,[rax+0x5cf0]
  664c13:	mov    rax,QWORD PTR [rbp-0x230]
  664c1a:	mov    rsi,rax
  664c1d:	mov    rdi,rdx
  664c20:	call   0x52f964
  664c25:	jmp    0x66812f
  664c2a:	mov    rax,QWORD PTR [rbp-0x238]
  664c31:	mov    eax,DWORD PTR [rax+0x2]
  664c34:	mov    esi,eax
  664c36:	mov    rax,QWORD PTR [rip+0x182988b]        # 0x1e8e4c8 ; reloc g_GlobalVariable @ 0x1f67ea0
  664c3d:	lea    rdi,[rax+0x28]
  664c41:	call   0x4cde1e
  664c46:	mov    DWORD PTR [rbp-0x1e4],eax
  664c4c:	cmp    DWORD PTR [rbp-0x1e4],0x0
  664c53:	jle    0x66803b
  664c59:	mov    rax,QWORD PTR [rip+0x1829868]        # 0x1e8e4c8 ; reloc g_GlobalVariable @ 0x1f67ea0
  664c60:	mov    rax,QWORD PTR [rax+0x12a9e8]
  664c67:	mov    edx,DWORD PTR [rbp-0x1e4]
  664c6d:	mov    esi,edx
  664c6f:	mov    rdi,rax
  664c72:	call   0x4bb42e
  664c77:	mov    QWORD PTR [rbp-0x1e0],rax
  664c7e:	cmp    QWORD PTR [rbp-0x1e0],0x0
  664c86:	je     0x668041
  664c8c:	mov    rax,QWORD PTR [rbp-0x1e0]
  664c93:	lea    rdx,[rax+0x1c0]
  664c9a:	mov    rax,QWORD PTR [rbp-0x230]
  664ca1:	mov    rsi,rax
  664ca4:	mov    rdi,rdx
  664ca7:	call   0x60ce14
  664cac:	mov    rax,QWORD PTR [rbp-0x1e0]
  664cb3:	mov    rdi,rax
  664cb6:	call   0x5ffb94
  664cbb:	mov    QWORD PTR [rbp-0x1d8],rax
  664cc2:	cmp    QWORD PTR [rbp-0x1d8],0x0
  664cca:	je     0x668047
  664cd0:	mov    rax,QWORD PTR [rbp-0x1d8]
  664cd7:	lea    rdx,[rax+0x5cf0]
  664cde:	mov    rax,QWORD PTR [rbp-0x230]
  664ce5:	mov    rsi,rax
  664ce8:	mov    rdi,rdx
  664ceb:	call   0x52f964
  664cf0:	mov    rdx,QWORD PTR [rbp-0x230]
  664cf7:	mov    rax,QWORD PTR [rbp-0x1d8]
  664cfe:	mov    rsi,rax
  664d01:	mov    rax,QWORD PTR [rip+0x1827ce0]        # 0x1e8c9e8 ; reloc g_GlobalFunction @ 0x210aec0
  664d08:	lea    rdi,[rax+0x2950]
  664d0f:	call   0x651360
  664d14:	mov    rdx,QWORD PTR [rbp-0x230]
  664d1b:	mov    rax,QWORD PTR [rbp-0x1d8]
  664d22:	mov    rsi,rax
  664d25:	mov    rax,QWORD PTR [rip+0x1827cbc]        # 0x1e8c9e8 ; reloc g_GlobalFunction @ 0x210aec0
  664d2c:	lea    rdi,[rax+0x2950]
  664d33:	call   0x651574
  664d38:	jmp    0x66812f
  664d3d:	cmp    DWORD PTR [rbp-0x85c],0x0
  664d44:	jns    0x664d8e
  664d46:	mov    eax,DWORD PTR [rbp-0x85c]
  664d4c:	mov    edx,eax
  664d4e:	neg    edx
  664d50:	mov    rax,QWORD PTR [rip+0x1829771]        # 0x1e8e4c8 ; reloc g_GlobalVariable @ 0x1f67ea0
  664d57:	mov    rax,QWORD PTR [rax+0x1307a8]
  664d5e:	mov    esi,edx
  664d60:	mov    rdi,rax
  664d63:	call   0x4d53e0
  664d68:	mov    edx,DWORD PTR [rax+0x150]
  664d6e:	mov    rax,QWORD PTR [rbp-0x238]
  664d75:	mov    eax,DWORD PTR [rax+0x2]
  664d78:	mov    esi,eax
  664d7a:	mov    rax,QWORD PTR [rip+0x182759f]        # 0x1e8c320 ; reloc g_ObjSet @ 0x29d9d60
  664d81:	mov    rdi,rax
  664d84:	call   0x7b24ea
  664d89:	jmp    0x66812f
  664d8e:	mov    rax,QWORD PTR [rbp-0x230]
  664d95:	mov    edx,DWORD PTR [rax+0x2fc]
  664d9b:	mov    rax,QWORD PTR [rbp-0x238]
  664da2:	mov    eax,DWORD PTR [rax+0x2]
  664da5:	mov    esi,eax
  664da7:	mov    rax,QWORD PTR [rip+0x1827572]        # 0x1e8c320 ; reloc g_ObjSet @ 0x29d9d60
  664dae:	mov    rdi,rax
  664db1:	call   0x7b24ea
  664db6:	jmp    0x66812f
  664dbb:	mov    rax,QWORD PTR [rbp-0x238]
  664dc2:	mov    edx,DWORD PTR [rax+0x2]
  664dc5:	mov    rax,QWORD PTR [rbp-0x230]
  664dcc:	mov    esi,edx
  664dce:	mov    rdi,rax
  664dd1:	call   0x4ddb5c
  664dd6:	jmp    0x66812f
  664ddb:	mov    rax,QWORD PTR [rbp-0x238]
  664de2:	movzx  eax,BYTE PTR [rax+0x4]
  664de6:	movzx  ecx,al
  664de9:	mov    rax,QWORD PTR [rbp-0x238]
  664df0:	movzx  eax,BYTE PTR [rax+0x3]
  664df4:	movzx  edx,al
  664df7:	mov    rax,QWORD PTR [rbp-0x238]
  664dfe:	movzx  eax,BYTE PTR [rax+0x2]
  664e02:	movzx  eax,al
  664e05:	mov    rbx,QWORD PTR [rbp-0x230]
  664e0c:	add    rbx,0x3a8
  664e13:	mov    esi,eax
  664e15:	mov    rdi,rbx
  664e18:	call   0x764e3e
  664e1d:	jmp    0x66812f
  664e22:	mov    rax,QWORD PTR [rbp-0x238]
  664e29:	movzx  eax,BYTE PTR [rax+0x4]
  664e2d:	movzx  ebx,al
  664e30:	mov    rax,QWORD PTR [rbp-0x238]
  664e37:	movzx  eax,BYTE PTR [rax+0x3]
  664e3b:	movzx  ecx,al
  664e3e:	mov    rax,QWORD PTR [rbp-0x238]
  664e45:	movzx  eax,BYTE PTR [rax+0x2]
  664e49:	movzx  edx,al
  664e4c:	mov    rax,QWORD PTR [rbp-0x230]
  664e53:	mov    r8d,ebx
  664e56:	mov    rsi,rax
  664e59:	mov    rax,QWORD PTR [rip+0x1829668]        # 0x1e8e4c8 ; reloc g_GlobalVariable @ 0x1f67ea0
  664e60:	lea    rdi,[rax+0x12e288]
  664e67:	call   0x942f9e
  664e6c:	jmp    0x66812f
  664e71:	mov    rax,QWORD PTR [rbp-0x238]
  664e78:	mov    edx,DWORD PTR [rax+0x2]
  664e7b:	mov    rax,QWORD PTR [rbp-0x230]
  664e82:	mov    esi,edx
  664e84:	mov    rdi,rax
  664e87:	call   0x4dd584
  664e8c:	jmp    0x66812f
  664e91:	mov    rax,QWORD PTR [rbp-0x238]
  664e98:	mov    eax,DWORD PTR [rax+0x2]
  664e9b:	mov    rdx,QWORD PTR [rbp-0x230]
  664ea2:	add    rdx,0x3a8
  664ea9:	mov    esi,eax
  664eab:	mov    rdi,rdx
  664eae:	call   0x765e16
  664eb3:	mov    DWORD PTR [rbp-0x1d0],eax
  664eb9:	cmp    DWORD PTR [rbp-0x1d0],0x0
  664ec0:	jle    0x66804d
  664ec6:	mov    eax,DWORD PTR [rbp-0x1d0]
  664ecc:	mov    rcx,QWORD PTR [rbp-0x230]
  664ed3:	movsxd rdx,eax
  664ed6:	mov    rax,rdx
  664ed9:	shl    rax,0x2
  664edd:	add    rax,rdx
  664ee0:	shl    rax,0x2
  664ee4:	lea    rax,[rcx+rax*1]
  664ee8:	add    rax,0x640
  664eee:	mov    eax,DWORD PTR [rax+0x10]
  664ef1:	mov    DWORD PTR [rbp-0x1cc],eax
  664ef7:	cmp    DWORD PTR [rbp-0x1cc],0x0
  664efe:	jle    0x668053
  664f04:	mov    rax,QWORD PTR [rbp-0x230]
  664f0b:	mov    edx,DWORD PTR [rax+0x35c]
  664f11:	mov    ecx,DWORD PTR [rbp-0x1cc]
  664f17:	mov    eax,DWORD PTR [rbp-0x85c]
  664f1d:	mov    esi,eax
  664f1f:	mov    rax,QWORD PTR [rip+0x182478a]        # 0x1e896b0 ; reloc g_BuySell @ 0x2812b40
  664f26:	mov    rdi,rax
  664f29:	call   0x6fd8ec
  664f2e:	jmp    0x66812f
  664f33:	mov    rax,QWORD PTR [rbp-0x238]
  664f3a:	mov    edx,DWORD PTR [rax+0x2]
  664f3d:	mov    rax,QWORD PTR [rbp-0x230]
  664f44:	mov    esi,edx
  664f46:	mov    rdi,rax
  664f49:	call   0x4e1696
  664f4e:	jmp    0x66812f
  664f53:	mov    rax,QWORD PTR [rbp-0x230]
  664f5a:	mov    rdi,rax
  664f5d:	call   0x4e1040
  664f62:	jmp    0x66812f
  664f67:	mov    rax,QWORD PTR [rbp-0x230]
  664f6e:	add    rax,0x5cf0
  664f74:	mov    rdi,rax
  664f77:	call   0x52fab2
  664f7c:	jmp    0x66812f
  664f81:	mov    rax,QWORD PTR [rbp-0x238]
  664f88:	mov    edx,DWORD PTR [rax+0x2]
  664f8b:	mov    eax,DWORD PTR [rbp-0x85c]
  664f91:	mov    ecx,0x0
  664f96:	mov    esi,eax
  664f98:	mov    rax,QWORD PTR [rip+0x1829529]        # 0x1e8e4c8 ; reloc g_GlobalVariable @ 0x1f67ea0
  664f9f:	lea    rdi,[rax+0x12cee0]
  664fa6:	call   0x850112
  664fab:	jmp    0x66812f
  664fb0:	mov    rax,QWORD PTR [rbp-0x238]
  664fb7:	mov    edx,DWORD PTR [rax+0x2]
  664fba:	mov    eax,DWORD PTR [rbp-0x85c]
  664fc0:	mov    ecx,0x1
  664fc5:	mov    esi,eax
  664fc7:	mov    rax,QWORD PTR [rip+0x18294fa]        # 0x1e8e4c8 ; reloc g_GlobalVariable @ 0x1f67ea0
  664fce:	lea    rdi,[rax+0x12cee0]
  664fd5:	call   0x850112
  664fda:	jmp    0x66812f
  664fdf:	mov    rax,QWORD PTR [rbp-0x238]
  664fe6:	mov    edx,DWORD PTR [rax+0x2]
  664fe9:	mov    eax,DWORD PTR [rbp-0x85c]
  664fef:	mov    ecx,0x2
  664ff4:	mov    esi,eax
  664ff6:	mov    rax,QWORD PTR [rip+0x18294cb]        # 0x1e8e4c8 ; reloc g_GlobalVariable @ 0x1f67ea0
  664ffd:	lea    rdi,[rax+0x12cee0]
  665004:	call   0x850112
  665009:	jmp    0x66812f
  66500e:	mov    rax,QWORD PTR [rbp-0x238]
  665015:	mov    edx,DWORD PTR [rax+0x2]
  665018:	mov    eax,DWORD PTR [rbp-0x85c]
  66501e:	mov    ecx,0xffffffff
  665023:	mov    esi,eax
  665025:	mov    rax,QWORD PTR [rip+0x182949c]        # 0x1e8e4c8 ; reloc g_GlobalVariable @ 0x1f67ea0
  66502c:	lea    rdi,[rax+0x12cee0]
  665033:	call   0x851d94
  665038:	jmp    0x66812f
  66503d:	mov    rax,QWORD PTR [rbp-0x238]
  665044:	mov    edx,DWORD PTR [rax+0x2]
  665047:	mov    eax,DWORD PTR [rbp-0x85c]
  66504d:	mov    ecx,0xfffffffd
  665052:	mov    esi,eax
  665054:	mov    rax,QWORD PTR [rip+0x182946d]        # 0x1e8e4c8 ; reloc g_GlobalVariable @ 0x1f67ea0
  66505b:	lea    rdi,[rax+0x12cee0]
  665062:	call   0x851d94
  665067:	jmp    0x66812f
  66506c:	mov    rax,QWORD PTR [rbp-0x238]
  665073:	mov    edx,DWORD PTR [rax+0x2]
  665076:	mov    eax,DWORD PTR [rbp-0x85c]
  66507c:	mov    ecx,0xfffffffc
  665081:	mov    esi,eax
  665083:	mov    rax,QWORD PTR [rip+0x182943e]        # 0x1e8e4c8 ; reloc g_GlobalVariable @ 0x1f67ea0
  66508a:	lea    rdi,[rax+0x12cee0]
  665091:	call   0x851d94
  665096:	jmp    0x66812f
  66509b:	mov    rax,QWORD PTR [rbp-0x238]
  6650a2:	mov    edx,DWORD PTR [rax+0x2]
  6650a5:	mov    eax,DWORD PTR [rbp-0x85c]
  6650ab:	mov    ecx,0x3
  6650b0:	mov    esi,eax
  6650b2:	mov    rax,QWORD PTR [rip+0x182940f]        # 0x1e8e4c8 ; reloc g_GlobalVariable @ 0x1f67ea0
  6650b9:	lea    rdi,[rax+0x12cee0]
  6650c0:	call   0x850112
  6650c5:	jmp    0x66812f
  6650ca:	mov    rax,QWORD PTR [rbp-0x230]
  6650d1:	mov    edx,DWORD PTR [rax+0x178]
  6650d7:	mov    rax,QWORD PTR [rip+0x18293ea]        # 0x1e8e4c8 ; reloc g_GlobalVariable @ 0x1f67ea0
  6650de:	mov    rax,QWORD PTR [rax+0x12a9e8]
  6650e5:	mov    esi,edx
  6650e7:	mov    rdi,rax
  6650ea:	call   0x4bb42e
  6650ef:	mov    QWORD PTR [rbp-0x1c8],rax
  6650f6:	mov    rax,QWORD PTR [rbp-0x1c8]
  6650fd:	movzx  eax,BYTE PTR [rax+0xd2]
  665104:	movsx  eax,al
  665107:	mov    DWORD PTR [rbp-0x1c0],eax
  66510d:	mov    rax,QWORD PTR [rbp-0x238]
  665114:	mov    eax,DWORD PTR [rax+0x2]
  665117:	mov    DWORD PTR [rbp-0x1bc],eax
  66511d:	mov    QWORD PTR [rbp-0x350],0x0
  665128:	lea    rbx,[rbp-0x348]
  66512f:	mov    eax,0x0
  665134:	mov    edx,0x9
  665139:	mov    rdi,rbx
  66513c:	mov    rcx,rdx
  66513f:	rep stos QWORD PTR es:[rdi],rax
  665142:	cmp    DWORD PTR [rbp-0x1c0],0x20
  665149:	ja     0x665426
  66514f:	mov    eax,DWORD PTR [rbp-0x1c0]
  665155:	lea    rdx,[rax*4+0x0]
  66515d:	lea    rax,[rip+0xd46118]        # 0x13ab27c
  665164:	mov    eax,DWORD PTR [rdx+rax*1]
  665167:	movsxd rdx,eax
  66516a:	lea    rax,[rip+0xd4610b]        # 0x13ab27c
  665171:	lea    rax,[rdx+rax*1]
  665175:	jmp    rax
  665177:	lea    rax,[rbp-0x350]
  66517e:	mov    edx,0x23
  665183:	lea    rsi,[rip+0xd45876]        # 0x13aaa00
  66518a:	mov    rdi,rax
  66518d:	call   0x44bfc8
  665192:	jmp    0x665426
  665197:	lea    rax,[rbp-0x350]
  66519e:	mov    edx,0x23
  6651a3:	lea    rsi,[rip+0xd4587e]        # 0x13aaa28
  6651aa:	mov    rdi,rax
  6651ad:	call   0x44bfc8
  6651b2:	jmp    0x665426
  6651b7:	lea    rax,[rbp-0x350]
  6651be:	mov    edx,0x23
  6651c3:	lea    rsi,[rip+0xd45886]        # 0x13aaa50
  6651ca:	mov    rdi,rax
  6651cd:	call   0x44bfc8
  6651d2:	jmp    0x665426
  6651d7:	lea    rax,[rbp-0x350]
  6651de:	mov    edx,0x25
  6651e3:	lea    rsi,[rip+0xd4588e]        # 0x13aaa78
  6651ea:	mov    rdi,rax
  6651ed:	call   0x44bfc8
  6651f2:	jmp    0x665426
  6651f7:	lea    rax,[rbp-0x350]
  6651fe:	mov    edx,0x25
  665203:	lea    rsi,[rip+0xd45896]        # 0x13aaaa0
  66520a:	mov    rdi,rax
  66520d:	call   0x44bfc8
  665212:	jmp    0x665426
  665217:	lea    rax,[rbp-0x350]
  66521e:	mov    edx,0x27
  665223:	lea    rsi,[rip+0xd4589e]        # 0x13aaac8
  66522a:	mov    rdi,rax
  66522d:	call   0x44bfc8
  665232:	jmp    0x665426
  665237:	lea    rax,[rbp-0x350]
  66523e:	mov    edx,0x27
  665243:	lea    rsi,[rip+0xd458a6]        # 0x13aaaf0
  66524a:	mov    rdi,rax
  66524d:	call   0x44bfc8
  665252:	jmp    0x665426
  665257:	lea    rax,[rbp-0x350]
  66525e:	mov    edx,0x25
  665263:	lea    rsi,[rip+0xd458ae]        # 0x13aab18
  66526a:	mov    rdi,rax
  66526d:	call   0x44bfc8
  665272:	jmp    0x665426
  665277:	lea    rax,[rbp-0x350]
  66527e:	mov    edx,0x25
  665283:	lea    rsi,[rip+0xd458b6]        # 0x13aab40
  66528a:	mov    rdi,rax
  66528d:	call   0x44bfc8
  665292:	jmp    0x665426
  665297:	lea    rax,[rbp-0x350]
  66529e:	mov    edx,0x27
  6652a3:	lea    rsi,[rip+0xd458be]        # 0x13aab68
  6652aa:	mov    rdi,rax
  6652ad:	call   0x44bfc8
  6652b2:	jmp    0x665426
  6652b7:	lea    rax,[rbp-0x350]
  6652be:	mov    edx,0x27
  6652c3:	lea    rsi,[rip+0xd458c6]        # 0x13aab90
  6652ca:	mov    rdi,rax
  6652cd:	call   0x44bfc8
  6652d2:	jmp    0x665426
  6652d7:	lea    rax,[rbp-0x350]
  6652de:	mov    edx,0x29
  6652e3:	lea    rsi,[rip+0xd458ce]        # 0x13aabb8
  6652ea:	mov    rdi,rax
  6652ed:	call   0x44bfc8
  6652f2:	jmp    0x665426
  6652f7:	lea    rax,[rbp-0x350]
  6652fe:	mov    edx,0x29
  665303:	lea    rsi,[rip+0xd458de]        # 0x13aabe8
  66530a:	mov    rdi,rax
  66530d:	call   0x44bfc8
  665312:	jmp    0x665426
  665317:	lea    rax,[rbp-0x350]
  66531e:	mov    edx,0x23
  665323:	lea    rsi,[rip+0xd458ee]        # 0x13aac18
  66532a:	mov    rdi,rax
  66532d:	call   0x44bfc8
  665332:	jmp    0x665426
  665337:	lea    rax,[rbp-0x350]
  66533e:	mov    edx,0x25
  665343:	lea    rsi,[rip+0xd458f6]        # 0x13aac40
  66534a:	mov    rdi,rax
  66534d:	call   0x44bfc8
  665352:	jmp    0x665426
  665357:	lea    rax,[rbp-0x350]
  66535e:	mov    edx,0x23
  665363:	lea    rsi,[rip+0xd458fe]        # 0x13aac68
  66536a:	mov    rdi,rax
  66536d:	call   0x44bfc8
  665372:	jmp    0x665426
  665377:	lea    rax,[rbp-0x350]
  66537e:	mov    edx,0x23
  665383:	lea    rsi,[rip+0xd45906]        # 0x13aac90
  66538a:	mov    rdi,rax
  66538d:	call   0x44bfc8
  665392:	jmp    0x665426
  665397:	lea    rax,[rbp-0x350]
  66539e:	mov    edx,0x23
  6653a3:	lea    rsi,[rip+0xd4590e]        # 0x13aacb8
  6653aa:	mov    rdi,rax
  6653ad:	call   0x44bfc8
  6653b2:	jmp    0x665426
  6653b4:	lea    rax,[rbp-0x350]
  6653bb:	mov    edx,0x21
  6653c0:	lea    rsi,[rip+0xd45919]        # 0x13aace0
  6653c7:	mov    rdi,rax
  6653ca:	call   0x44bfc8
  6653cf:	jmp    0x665426
  6653d1:	lea    rax,[rbp-0x350]
  6653d8:	mov    edx,0x23
  6653dd:	lea    rsi,[rip+0xd45924]        # 0x13aad08
  6653e4:	mov    rdi,rax
  6653e7:	call   0x44bfc8
  6653ec:	jmp    0x665426
  6653ee:	lea    rax,[rbp-0x350]
  6653f5:	mov    edx,0x23
  6653fa:	lea    rsi,[rip+0xd4592f]        # 0x13aad30
  665401:	mov    rdi,rax
  665404:	call   0x44bfc8
  665409:	jmp    0x665426
  66540b:	lea    rax,[rbp-0x350]
  665412:	mov    edx,0x23
  665417:	lea    rsi,[rip+0xd4593a]        # 0x13aad58
  66541e:	mov    rdi,rax
  665421:	call   0x44bfc8
  665426:	mov    QWORD PTR [rbp-0x1b8],0x0
  665431:	movzx  eax,BYTE PTR [rbp-0x350]
  665438:	test   al,al
  66543a:	je     0x668059
  665440:	lea    rax,[rbp-0x350]
  665447:	mov    rsi,rax
  66544a:	mov    rax,QWORD PTR [rip+0x1827e4f]        # 0x1e8d2a0 ; reloc g_LuaScript @ 0x2111080
  665451:	mov    rdi,rax
  665454:	call   0x6f648c
  665459:	mov    QWORD PTR [rbp-0x1b8],rax
  665460:	cmp    QWORD PTR [rbp-0x1b8],0x0
  665468:	jne    0x665494
  66546a:	mov    rax,QWORD PTR [rip+0x1827d4f]        # 0x1e8d1c0 ; reloc g_strTable @ 0x49043e0
  665471:	lea    rax,[rax+0x35500]
  665478:	lea    rdx,[rbp-0x350]
  66547f:	mov    rsi,rdx
  665482:	mov    rdi,rax
  665485:	mov    eax,0x0
  66548a:	call   0xf5ef64
  66548f:	jmp    0x66812f
  665494:	lea    rax,[rbp-0x350]
  66549b:	mov    rdi,rax
  66549e:	call   0xf5680b
  6654a3:	mov    rdx,QWORD PTR [rbp-0x230]
  6654aa:	mov    DWORD PTR [rdx+0x875a8],eax
  6654b0:	mov    DWORD PTR [rbp-0x244],0x1
  6654ba:	lea    rdx,[rbp-0x244]
  6654c1:	mov    rax,QWORD PTR [rbp-0x1b8]
  6654c8:	mov    rsi,rdx
  6654cb:	mov    rdi,rax
  6654ce:	call   0xf6794e
  6654d3:	cvtsi2sd xmm0,DWORD PTR [rbp-0x85c]
  6654db:	mov    rax,QWORD PTR [rbp-0x1b8]
  6654e2:	mov    rdi,rax
  6654e5:	call   0xf67ba6
  6654ea:	mov    rax,QWORD PTR [rbp-0x1b8]
  6654f1:	lea    rsi,[rip+0xd45883]        # 0x13aad7b ; 'PlayerIndex'
  6654f8:	mov    rdi,rax
  6654fb:	call   0xf67aaa
  665500:	mov    rax,QWORD PTR [rbp-0x1b8]
  665507:	mov    rax,QWORD PTR [rax]
  66550a:	add    rax,0x38
  66550e:	mov    rbx,QWORD PTR [rax]
  665511:	mov    edx,DWORD PTR [rbp-0x1bc]
  665517:	mov    rax,QWORD PTR [rbp-0x1b8]
  66551e:	mov    r8d,edx
  665521:	lea    rcx,[rip+0xd453bb]        # 0x13aa8e3 ; 'd'
  665528:	mov    edx,0x0
  66552d:	lea    rsi,[rip+0xd45853]        # 0x13aad87 ; 'learnskill'
  665534:	mov    rdi,rax
  665537:	mov    eax,0x0
  66553c:	call   rbx
  66553e:	mov    edx,DWORD PTR [rbp-0x244]
  665544:	mov    rax,QWORD PTR [rbp-0x1b8]
  66554b:	mov    esi,edx
  66554d:	mov    rdi,rax
  665550:	call   0xf6798e
  665555:	mov    rax,QWORD PTR [rbp-0x230]
  66555c:	mov    edx,DWORD PTR [rbp-0x1bc]
  665562:	mov    DWORD PTR [rax+0x871a0],edx
  665568:	jmp    0x66812f
  66556d:	mov    rax,QWORD PTR [rbp-0x238]
  665574:	mov    eax,DWORD PTR [rax+0x2]
  665577:	shr    eax,0x18
  66557a:	mov    DWORD PTR [rbp-0x1ac],eax
  665580:	mov    rax,QWORD PTR [rbp-0x238]
  665587:	mov    eax,DWORD PTR [rax+0x2]
  66558a:	shr    eax,0x10
  66558d:	and    eax,0xff
  665592:	mov    DWORD PTR [rbp-0x1a8],eax
  665598:	mov    rax,QWORD PTR [rbp-0x238]
  66559f:	mov    eax,DWORD PTR [rax+0x2]
  6655a2:	shr    eax,0x8
  6655a5:	and    eax,0xff
  6655aa:	mov    DWORD PTR [rbp-0x1a4],eax
  6655b0:	mov    rax,QWORD PTR [rbp-0x238]
  6655b7:	mov    eax,DWORD PTR [rax+0x2]
  6655ba:	and    eax,0xff
  6655bf:	mov    DWORD PTR [rbp-0x1a0],eax
  6655c5:	cmp    DWORD PTR [rbp-0x1a8],0x0
  6655cc:	js     0x66805f
  6655d2:	cmp    DWORD PTR [rbp-0x1a8],0x18
  6655d9:	jg     0x668065
  6655df:	mov    eax,DWORD PTR [rbp-0x1a8]
  6655e5:	movsxd rdx,eax
  6655e8:	mov    rax,rdx
  6655eb:	add    rax,rax
  6655ee:	add    rax,rdx
  6655f1:	shl    rax,0x3
  6655f5:	add    rax,0x3f0
  6655fb:	add    rax,QWORD PTR [rbp-0x230]
  665602:	lea    rcx,[rax+0x8]
  665606:	mov    edx,DWORD PTR [rbp-0x1a4]
  66560c:	mov    eax,DWORD PTR [rbp-0x1a0]
  665612:	mov    esi,eax
  665614:	mov    rdi,rcx
  665617:	call   0x74401a
  66561c:	mov    DWORD PTR [rbp-0x19c],eax
  665622:	cmp    DWORD PTR [rbp-0x19c],0x0
  665629:	jle    0x66806b
  66562f:	mov    eax,DWORD PTR [rbp-0x19c]
  665635:	mov    rcx,QWORD PTR [rbp-0x230]
  66563c:	movsxd rdx,eax
  66563f:	mov    rax,rdx
  665642:	shl    rax,0x2
  665646:	add    rax,rdx
  665649:	shl    rax,0x2
  66564d:	lea    rax,[rcx+rax*1]
  665651:	add    rax,0x640
  665657:	mov    edx,DWORD PTR [rax+0x10]
  66565a:	mov    rax,QWORD PTR [rip+0x1828e67]        # 0x1e8e4c8 ; reloc g_GlobalVariable @ 0x1f67ea0
  665661:	mov    rax,QWORD PTR [rax+0x12a9f8]
  665668:	mov    esi,edx
  66566a:	mov    rdi,rax
  66566d:	call   0x4f3e80
  665672:	mov    QWORD PTR [rbp-0x198],rax
  665679:	cmp    QWORD PTR [rbp-0x198],0x0
  665681:	je     0x668071
  665687:	mov    rax,QWORD PTR [rbp-0x238]
  66568e:	movzx  eax,BYTE PTR [rax+0x1]
  665692:	cmp    al,0xc
  665694:	jne    0x6656bd
  665696:	mov    rax,QWORD PTR [rbp-0x198]
  66569d:	mov    rdi,rax
  6656a0:	call   0x4b9eca
  6656a5:	mov    edx,eax
  6656a7:	mov    rax,QWORD PTR [rbp-0x230]
  6656ae:	mov    esi,edx
  6656b0:	mov    rdi,rax
  6656b3:	call   0x4de98e
  6656b8:	jmp    0x66812f
  6656bd:	mov    rax,QWORD PTR [rbp-0x238]
  6656c4:	movzx  eax,BYTE PTR [rax+0x1]
  6656c8:	cmp    al,0x10
  6656ca:	jne    0x6656f6
  6656cc:	mov    rax,QWORD PTR [rbp-0x198]
  6656d3:	mov    rdi,rax
  6656d6:	call   0x4b9eca
  6656db:	mov    edx,eax
  6656dd:	mov    rax,QWORD PTR [rbp-0x230]
  6656e4:	mov    esi,0x1
  6656e9:	mov    rdi,rax
  6656ec:	call   0x4defbc
  6656f1:	jmp    0x66812f
  6656f6:	mov    rax,QWORD PTR [rbp-0x238]
  6656fd:	movzx  eax,BYTE PTR [rax+0x1]
  665701:	cmp    al,0x11
  665703:	jne    0x665735
  665705:	cmp    DWORD PTR [rbp-0x1ac],0x0
  66570c:	jne    0x665735
  66570e:	mov    rax,QWORD PTR [rbp-0x198]
  665715:	mov    rdi,rax
  665718:	call   0x4b9eca
  66571d:	mov    edx,eax
  66571f:	mov    rax,QWORD PTR [rbp-0x230]
  665726:	mov    esi,0x2
  66572b:	mov    rdi,rax
  66572e:	call   0x4defbc
  665733:	jmp    0x6657b1
  665735:	mov    rax,QWORD PTR [rbp-0x238]
  66573c:	movzx  eax,BYTE PTR [rax+0x1]
  665740:	cmp    al,0x11
  665742:	jne    0x665774
  665744:	cmp    DWORD PTR [rbp-0x1ac],0x1
  66574b:	jne    0x665774
  66574d:	mov    rax,QWORD PTR [rbp-0x198]
  665754:	mov    rdi,rax
  665757:	call   0x4b9eca
  66575c:	mov    edx,eax
  66575e:	mov    rax,QWORD PTR [rbp-0x230]
  665765:	mov    esi,0x4
  66576a:	mov    rdi,rax
  66576d:	call   0x4defbc
  665772:	jmp    0x6657b1
  665774:	mov    rax,QWORD PTR [rbp-0x238]
  66577b:	movzx  eax,BYTE PTR [rax+0x1]
  66577f:	cmp    al,0x12
  665781:	jne    0x668077
  665787:	mov    rax,QWORD PTR [rbp-0x198]
  66578e:	mov    rdi,rax
  665791:	call   0x4b9eca
  665796:	mov    edx,eax
  665798:	mov    rax,QWORD PTR [rbp-0x230]
  66579f:	mov    esi,0x3
  6657a4:	mov    rdi,rax
  6657a7:	call   0x4defbc
  6657ac:	jmp    0x66812f
  6657b1:	jmp    0x66812f
  6657b6:	mov    rax,QWORD PTR [rbp-0x238]
  6657bd:	movzx  eax,WORD PTR [rax+0x4]
  6657c1:	movzx  edx,ax
  6657c4:	mov    rax,QWORD PTR [rbp-0x238]
  6657cb:	movzx  eax,WORD PTR [rax+0x2]
  6657cf:	movzx  eax,al
  6657d2:	mov    rcx,QWORD PTR [rbp-0x230]
  6657d9:	lea    rbx,[rcx+0xc0]
  6657e0:	mov    ecx,0x0
  6657e5:	mov    esi,eax
  6657e7:	mov    rdi,rbx
  6657ea:	call   0x6309a2
  6657ef:	jmp    0x66812f
  6657f4:	mov    rax,QWORD PTR [rbp-0x238]
  6657fb:	mov    eax,DWORD PTR [rax+0x2]
  6657fe:	mov    edx,eax
  665800:	and    edx,0xffffff
  665806:	mov    rax,QWORD PTR [rbp-0x238]
  66580d:	mov    eax,DWORD PTR [rax+0x2]
  665810:	shr    eax,0x18
  665813:	mov    ecx,eax
  665815:	mov    rax,QWORD PTR [rbp-0x230]
  66581c:	mov    esi,ecx
  66581e:	mov    rdi,rax
  665821:	call   0x4e571e
  665826:	jmp    0x66812f
  66582b:	mov    rax,QWORD PTR [rbp-0x238]
  665832:	mov    eax,DWORD PTR [rax+0x2]
  665835:	mov    edx,eax
  665837:	and    edx,0xffffff
  66583d:	mov    rax,QWORD PTR [rbp-0x238]
  665844:	mov    eax,DWORD PTR [rax+0x2]
  665847:	shr    eax,0x18
  66584a:	mov    ecx,eax
  66584c:	mov    rax,QWORD PTR [rbp-0x230]
  665853:	mov    esi,ecx
  665855:	mov    rdi,rax
  665858:	call   0x4e5976
  66585d:	jmp    0x66812f
  665862:	mov    rax,QWORD PTR [rbp-0x238]
  665869:	mov    eax,DWORD PTR [rax+0x2]
  66586c:	mov    DWORD PTR [rbp-0x190],eax
  665872:	lea    rax,[rip+0x2024a0f]        # 0x268a288
  665879:	movzx  eax,BYTE PTR [rax]
  66587c:	test   al,al
  66587e:	jne    0x6658de
  665880:	lea    rdi,[rip+0x2024a01]        # 0x268a288
  665887:	call   0x44b2f8
  66588c:	test   eax,eax
  66588e:	setne  al
  665891:	test   al,al
  665893:	je     0x6658de
  665895:	mov    ebx,0x0
  66589a:	lea    rdi,[rip+0xd454f7]        # 0x13aad98 ; '\\script\\misc\\book_appendix\\callback.lua'
  6658a1:	call   0xf5680b
  6658a6:	mov    DWORD PTR [rip+0x20249e4],eax        # 0x268a290
  6658ac:	lea    rdi,[rip+0x20249d5]        # 0x268a288
  6658b3:	call   0x44b648
  6658b8:	jmp    0x6658de
  6658ba:	mov    r12d,edx
  6658bd:	mov    r13,rax
  6658c0:	test   bl,bl
  6658c2:	jne    0x6658d0
  6658c4:	lea    rdi,[rip+0x20249bd]        # 0x268a288
  6658cb:	call   0x44b418
  6658d0:	mov    rax,r13
  6658d3:	movsxd rdx,r12d
  6658d6:	mov    rdi,rax
  6658d9:	call   0x44b828
  6658de:	mov    eax,DWORD PTR [rip+0x20249ac]        # 0x268a290
  6658e4:	mov    edx,eax
  6658e6:	mov    rax,QWORD PTR [rbp-0x230]
  6658ed:	mov    ecx,DWORD PTR [rbp-0x190]
  6658f3:	mov    DWORD PTR [rsp],ecx
  6658f6:	lea    r9,[rip+0xd44fe6]        # 0x13aa8e3 ; 'd'
  6658fd:	mov    r8d,0x0
  665903:	lea    rcx,[rip+0xd454b6]        # 0x13aadc0 ; 'OnExchangePopur2'
  66590a:	mov    rsi,rax
  66590d:	mov    rax,QWORD PTR [rip+0x18270d4]        # 0x1e8c9e8 ; reloc g_GlobalFunction @ 0x210aec0
  665914:	mov    rdi,rax
  665917:	mov    eax,0x0
  66591c:	call   0x4b223a
  665921:	jmp    0x66812f
  665926:	mov    rax,QWORD PTR [rbp-0x238]
  66592d:	mov    eax,DWORD PTR [rax+0x2]
  665930:	mov    rdx,QWORD PTR [rbp-0x230]
  665937:	add    rdx,0x3a8
  66593e:	mov    esi,eax
  665940:	mov    rdi,rdx
  665943:	call   0x765e16
  665948:	mov    DWORD PTR [rbp-0x18c],eax
  66594e:	cmp    DWORD PTR [rbp-0x18c],0x0
  665955:	jle    0x66807d
  66595b:	mov    edx,DWORD PTR [rbp-0x18c]
  665961:	mov    rax,QWORD PTR [rbp-0x230]
  665968:	mov    esi,edx
  66596a:	mov    rdi,rax
  66596d:	call   0x4e64d6
  665972:	jmp    0x66812f
  665977:	mov    rax,QWORD PTR [rbp-0x238]
  66597e:	mov    edx,DWORD PTR [rax+0x2]
  665981:	mov    rax,QWORD PTR [rbp-0x230]
  665988:	mov    esi,edx
  66598a:	mov    rdi,rax
  66598d:	call   0x4e68c6
  665992:	jmp    0x66812f
  665997:	mov    rax,QWORD PTR [rbp-0x238]
  66599e:	mov    eax,DWORD PTR [rax+0x2]
  6659a1:	mov    rdx,QWORD PTR [rbp-0x230]
  6659a8:	add    rdx,0x87328
  6659af:	mov    esi,eax
  6659b1:	mov    rdi,rdx
  6659b4:	call   0x8f721c
  6659b9:	jmp    0x66812f
  6659be:	mov    rax,QWORD PTR [rip+0x1828b03]        # 0x1e8e4c8 ; reloc g_GlobalVariable @ 0x1f67ea0
  6659c5:	movzx  eax,BYTE PTR [rax+0x1309cd]
  6659cc:	xor    eax,0x1
  6659cf:	test   al,al
  6659d1:	jne    0x668083
  6659d7:	mov    rax,QWORD PTR [rbp-0x230]
  6659de:	mov    rdi,rax
  6659e1:	call   0x4e3452
  6659e6:	mov    QWORD PTR [rbp-0x188],rax
  6659ed:	cmp    QWORD PTR [rbp-0x188],0x0
  6659f5:	je     0x668089
  6659fb:	mov    rax,QWORD PTR [rbp-0x238]
  665a02:	mov    ebx,DWORD PTR [rax+0x2]
  665a05:	mov    rax,QWORD PTR [rbp-0x188]
  665a0c:	mov    rdi,rax
  665a0f:	call   0x4b9eca
  665a14:	cmp    ebx,eax
  665a16:	sete   al
  665a19:	test   al,al
  665a1b:	jne    0x66808f
  665a21:	mov    rax,QWORD PTR [rbp-0x188]
  665a28:	mov    eax,DWORD PTR [rax+0x7c]
  665a2b:	test   eax,eax
  665a2d:	js     0x668095
  665a33:	mov    rax,QWORD PTR [rbp-0x188]
  665a3a:	mov    eax,DWORD PTR [rax+0x74]
  665a3d:	mov    DWORD PTR [rbp-0x17c],eax
  665a43:	mov    rax,QWORD PTR [rbp-0x188]
  665a4a:	mov    eax,DWORD PTR [rax+0x7c]
  665a4d:	mov    DWORD PTR [rbp-0x178],eax
  665a53:	mov    rax,QWORD PTR [rbp-0x238]
  665a5a:	mov    ecx,DWORD PTR [rax+0x2]
  665a5d:	mov    edx,DWORD PTR [rbp-0x178]
  665a63:	mov    eax,DWORD PTR [rbp-0x17c]
  665a69:	mov    esi,eax
  665a6b:	mov    rax,QWORD PTR [rip+0x1826f76]        # 0x1e8c9e8 ; reloc g_GlobalFunction @ 0x210aec0
  665a72:	lea    rdi,[rax+0x3420]
  665a79:	call   0x6417b0
  665a7e:	mov    DWORD PTR [rbp-0x174],eax
  665a84:	cmp    DWORD PTR [rbp-0x174],0x0
  665a8b:	jle    0x66809b
  665a91:	mov    rax,QWORD PTR [rip+0x1828a30]        # 0x1e8e4c8 ; reloc g_GlobalVariable @ 0x1f67ea0
  665a98:	mov    rax,QWORD PTR [rax+0x12a9e0]
  665a9f:	mov    edx,DWORD PTR [rbp-0x174]
  665aa5:	mov    esi,edx
  665aa7:	mov    rdi,rax
  665aaa:	call   0x4d4f3c
  665aaf:	mov    QWORD PTR [rbp-0x170],rax
  665ab6:	cmp    QWORD PTR [rbp-0x170],0x0
  665abe:	je     0x6680a1
  665ac4:	mov    rax,QWORD PTR [rbp-0x170]
  665acb:	lea    rdx,[rax+0x87328]
  665ad2:	mov    rax,QWORD PTR [rbp-0x188]
  665ad9:	mov    rsi,rax
  665adc:	mov    rdi,rdx
  665adf:	call   0x8f54a6
  665ae4:	jmp    0x66812f
  665ae9:	mov    rax,QWORD PTR [rbp-0x230]
  665af0:	lea    rdx,[rax+0x5148]
  665af7:	mov    rax,QWORD PTR [rbp-0x238]
  665afe:	mov    rsi,rax
  665b01:	mov    rdi,rdx
  665b04:	call   0x5420cc
  665b09:	jmp    0x66812f
  665b0e:	mov    rax,QWORD PTR [rbp-0x230]
  665b15:	lea    rdx,[rax+0x5148]
  665b1c:	mov    rax,QWORD PTR [rbp-0x238]
  665b23:	mov    rsi,rax
  665b26:	mov    rdi,rdx
  665b29:	call   0x5421fc
  665b2e:	jmp    0x66812f
  665b33:	mov    rax,QWORD PTR [rbp-0x230]
  665b3a:	lea    rdx,[rax+0x5148]
  665b41:	mov    rax,QWORD PTR [rbp-0x238]
  665b48:	mov    rsi,rax
  665b4b:	mov    rdi,rdx
  665b4e:	call   0x54232c
  665b53:	jmp    0x66812f
  665b58:	mov    rax,QWORD PTR [rbp-0x230]
  665b5f:	mov    rdi,rax
  665b62:	call   0x4e3452
  665b67:	mov    QWORD PTR [rbp-0x168],rax
  665b6e:	cmp    QWORD PTR [rbp-0x168],0x0
  665b76:	je     0x6680a7
  665b7c:	mov    rax,QWORD PTR [rbp-0x168]
  665b83:	mov    eax,DWORD PTR [rax+0x70]
  665b86:	mov    esi,eax
  665b88:	mov    rax,QWORD PTR [rip+0x18283d9]        # 0x1e8df68 ; reloc g_SubWorldSet @ 0x210e300
  665b8f:	mov    rdi,rax
  665b92:	call   0x6e8ade
  665b97:	movzx  eax,BYTE PTR [rax+0x1]
  665b9b:	test   al,al
  665b9d:	setle  al
  665ba0:	test   al,al
  665ba2:	je     0x665c07
  665ba4:	mov    rax,QWORD PTR [rbp-0x230]
  665bab:	mov    r12d,DWORD PTR [rax+0x91028]
  665bb2:	mov    rax,QWORD PTR [rbp-0x230]
  665bb9:	mov    r14d,DWORD PTR [rax+0x9100c]
  665bc0:	mov    rax,QWORD PTR [rbp-0x230]
  665bc7:	mov    r13d,DWORD PTR [rax+0x91008]
  665bce:	mov    rbx,QWORD PTR [rbp-0x230]
  665bd5:	call   0xd6d65a
  665bda:	mov    DWORD PTR [rsp],r12d
  665bde:	mov    r9d,r14d
  665be1:	mov    r8d,r13d
  665be4:	lea    rcx,[rip+0xd451ed]        # 0x13aadd8 ; 'event_player_start_offline_live'
  665beb:	lea    rdx,[rip+0xd45206]        # 0x13aadf8 ; 'sdd'
  665bf2:	mov    rsi,rbx
  665bf5:	mov    rdi,rax
  665bf8:	mov    eax,0x0
  665bfd:	call   0xd6d774
  665c02:	jmp    0x66812f
  665c07:	mov    rax,QWORD PTR [rip+0x18275b2]        # 0x1e8d1c0 ; reloc g_strTable @ 0x49043e0
  665c0e:	lea    rax,[rax+0x5c000]
  665c15:	mov    rdi,rax
  665c18:	call   0x44b3d8
  665c1d:	mov    r13d,eax
  665c20:	mov    rax,QWORD PTR [rip+0x1827599]        # 0x1e8d1c0 ; reloc g_strTable @ 0x49043e0
  665c27:	lea    r12,[rax+0x5c000]
  665c2e:	mov    rax,QWORD PTR [rip+0x182758b]        # 0x1e8d1c0 ; reloc g_strTable @ 0x49043e0
  665c35:	lea    rbx,[rax+0x2b500]
  665c3c:	mov    rax,QWORD PTR [rbp-0x230]
  665c43:	mov    rdi,rax
  665c46:	call   0x4dcef4
  665c4b:	mov    ecx,r13d
  665c4e:	mov    rdx,r12
  665c51:	mov    rsi,rbx
  665c54:	mov    edi,eax
  665c56:	call   0x703d6c
  665c5b:	jmp    0x66812f
  665c60:	mov    rax,QWORD PTR [rbp-0x230]
  665c67:	mov    esi,0x10
  665c6c:	mov    rdi,rax
  665c6f:	call   0x4d49b8
  665c74:	test   eax,eax
  665c76:	sete   al
  665c79:	test   al,al
  665c7b:	je     0x6680ad
  665c81:	mov    rax,QWORD PTR [rbp-0x230]
  665c88:	mov    rdi,rax
  665c8b:	call   0x4dd1ce
  665c90:	jmp    0x66812f
  665c95:	mov    rax,QWORD PTR [rbp-0x230]
  665c9c:	mov    esi,0x80000
  665ca1:	mov    rdi,rax
  665ca4:	call   0x4d49b8
  665ca9:	test   eax,eax
  665cab:	sete   al
  665cae:	test   al,al
  665cb0:	je     0x6680b0
  665cb6:	mov    rax,QWORD PTR [rbp-0x230]
  665cbd:	mov    edx,0x0
  665cc2:	mov    esi,0x40000
  665cc7:	mov    rdi,rax
  665cca:	call   0x4dcea8
  665ccf:	jmp    0x66812f
  665cd4:	mov    rax,QWORD PTR [rbp-0x230]
  665cdb:	mov    esi,0x8000
  665ce0:	mov    rdi,rax
  665ce3:	call   0x4d49b8
  665ce8:	test   eax,eax
  665cea:	sete   al
  665ced:	test   al,al
  665cef:	je     0x6680b3
  665cf5:	mov    rax,QWORD PTR [rbp-0x238]
  665cfc:	mov    eax,DWORD PTR [rax+0x2]
  665cff:	and    eax,0x1
  665d02:	test   al,al
  665d04:	je     0x665d19
  665d06:	mov    rax,QWORD PTR [rbp-0x230]
  665d0d:	mov    DWORD PTR [rax+0x91008],0x1
  665d17:	jmp    0x665d2a
  665d19:	mov    rax,QWORD PTR [rbp-0x230]
  665d20:	mov    DWORD PTR [rax+0x91008],0x0
  665d2a:	mov    rax,QWORD PTR [rbp-0x238]
  665d31:	mov    eax,DWORD PTR [rax+0x2]
  665d34:	and    eax,0x2
  665d37:	test   eax,eax
  665d39:	je     0x665d4e
  665d3b:	mov    rax,QWORD PTR [rbp-0x230]
  665d42:	mov    DWORD PTR [rax+0x9100c],0x1
  665d4c:	jmp    0x665d5f
  665d4e:	mov    rax,QWORD PTR [rbp-0x230]
  665d55:	mov    DWORD PTR [rax+0x9100c],0x0
  665d5f:	mov    rax,QWORD PTR [rbp-0x238]
  665d66:	mov    eax,DWORD PTR [rax+0x2]
  665d69:	and    eax,0x40
  665d6c:	test   eax,eax
  665d6e:	je     0x665d83
  665d70:	mov    rax,QWORD PTR [rbp-0x230]
  665d77:	mov    DWORD PTR [rax+0x91010],0x1
  665d81:	jmp    0x665d94
  665d83:	mov    rax,QWORD PTR [rbp-0x230]
  665d8a:	mov    DWORD PTR [rax+0x91010],0x0
  665d94:	mov    rax,QWORD PTR [rbp-0x238]
  665d9b:	mov    eax,DWORD PTR [rax+0x2]
  665d9e:	and    eax,0x8
  665da1:	test   eax,eax
  665da3:	je     0x665db8
  665da5:	mov    rax,QWORD PTR [rbp-0x230]
  665dac:	mov    DWORD PTR [rax+0x91018],0x1
  665db6:	jmp    0x665dc9
  665db8:	mov    rax,QWORD PTR [rbp-0x230]
  665dbf:	mov    DWORD PTR [rax+0x91018],0x0
  665dc9:	mov    rax,QWORD PTR [rbp-0x238]
  665dd0:	mov    eax,DWORD PTR [rax+0x2]
  665dd3:	and    eax,0x10
  665dd6:	test   eax,eax
  665dd8:	je     0x665ded
  665dda:	mov    rax,QWORD PTR [rbp-0x230]
  665de1:	mov    DWORD PTR [rax+0x9101c],0x1
  665deb:	jmp    0x665dfe
  665ded:	mov    rax,QWORD PTR [rbp-0x230]
  665df4:	mov    DWORD PTR [rax+0x9101c],0x0
  665dfe:	mov    rax,QWORD PTR [rbp-0x238]
  665e05:	mov    eax,DWORD PTR [rax+0x2]
  665e08:	and    eax,0x20
  665e0b:	test   eax,eax
  665e0d:	je     0x665e22
  665e0f:	mov    rax,QWORD PTR [rbp-0x230]
  665e16:	mov    DWORD PTR [rax+0x91020],0x1
  665e20:	jmp    0x665e33
  665e22:	mov    rax,QWORD PTR [rbp-0x230]
  665e29:	mov    DWORD PTR [rax+0x91020],0x0
  665e33:	mov    rax,QWORD PTR [rbp-0x238]
  665e3a:	mov    eax,DWORD PTR [rax+0x2]
  665e3d:	and    eax,0x80
  665e42:	test   eax,eax
  665e44:	je     0x665e59
  665e46:	mov    rax,QWORD PTR [rbp-0x230]
  665e4d:	mov    DWORD PTR [rax+0x91014],0x1
  665e57:	jmp    0x665e6a
  665e59:	mov    rax,QWORD PTR [rbp-0x230]
  665e60:	mov    DWORD PTR [rax+0x91014],0x0
  665e6a:	mov    rax,QWORD PTR [rbp-0x238]
  665e71:	mov    eax,DWORD PTR [rax+0x2]
  665e74:	and    eax,0x100
  665e79:	test   eax,eax
  665e7b:	je     0x665e90
  665e7d:	mov    rax,QWORD PTR [rbp-0x230]
  665e84:	mov    DWORD PTR [rax+0x91024],0x1
  665e8e:	jmp    0x665ea1
  665e90:	mov    rax,QWORD PTR [rbp-0x230]
  665e97:	mov    DWORD PTR [rax+0x91024],0x0
  665ea1:	mov    rax,QWORD PTR [rbp-0x238]
  665ea8:	mov    eax,DWORD PTR [rax+0x2]
  665eab:	and    eax,0x200
  665eb0:	test   eax,eax
  665eb2:	je     0x665ec7
  665eb4:	mov    rax,QWORD PTR [rbp-0x230]
  665ebb:	mov    DWORD PTR [rax+0x91028],0x1
  665ec5:	jmp    0x665ed8
  665ec7:	mov    rax,QWORD PTR [rbp-0x230]
  665ece:	mov    DWORD PTR [rax+0x91028],0x0
  665ed8:	mov    rax,QWORD PTR [rbp-0x238]
  665edf:	mov    eax,DWORD PTR [rax+0x2]
  665ee2:	and    eax,0x1000
  665ee7:	test   eax,eax
  665ee9:	je     0x665f01
  665eeb:	mov    rax,QWORD PTR [rbp-0x230]
  665ef2:	mov    DWORD PTR [rax+0x9102c],0x1
  665efc:	jmp    0x66812f
  665f01:	mov    rax,QWORD PTR [rbp-0x230]
  665f08:	mov    DWORD PTR [rax+0x9102c],0x0
  665f12:	jmp    0x66812f
  665f17:	mov    rax,QWORD PTR [rip+0x18285aa]        # 0x1e8e4c8 ; reloc g_GlobalVariable @ 0x1f67ea0
  665f1e:	mov    eax,DWORD PTR [rax+0x172ce4]
  665f24:	lea    edx,[rax+0x1]
  665f27:	mov    rax,QWORD PTR [rip+0x182859a]        # 0x1e8e4c8 ; reloc g_GlobalVariable @ 0x1f67ea0
  665f2e:	mov    DWORD PTR [rax+0x172ce4],edx
  665f34:	mov    rax,QWORD PTR [rbp-0x238]
  665f3b:	mov    eax,DWORD PTR [rax+0x2]
  665f3e:	test   eax,eax
  665f40:	je     0x6680b6
  665f46:	mov    rax,QWORD PTR [rip+0x182857b]        # 0x1e8e4c8 ; reloc g_GlobalVariable @ 0x1f67ea0
  665f4d:	mov    eax,DWORD PTR [rax+0x172ce8]
  665f53:	lea    edx,[rax+0x1]
  665f56:	mov    rax,QWORD PTR [rip+0x182856b]        # 0x1e8e4c8 ; reloc g_GlobalVariable @ 0x1f67ea0
  665f5d:	mov    DWORD PTR [rax+0x172ce8],edx
  665f63:	jmp    0x66812f
  665f68:	mov    rax,QWORD PTR [rbp-0x230]
  665f6f:	mov    edx,DWORD PTR [rax+0x178]
  665f75:	mov    rax,QWORD PTR [rip+0x182854c]        # 0x1e8e4c8 ; reloc g_GlobalVariable @ 0x1f67ea0
  665f7c:	mov    rax,QWORD PTR [rax+0x12a9e8]
  665f83:	mov    esi,edx
  665f85:	mov    rdi,rax
  665f88:	call   0x4bb42e
  665f8d:	mov    QWORD PTR [rbp-0x160],rax
  665f94:	cmp    QWORD PTR [rbp-0x160],0x0
  665f9c:	je     0x6680b9
  665fa2:	mov    rax,QWORD PTR [rbp-0x230]
  665fa9:	mov    rdi,rax
  665fac:	call   0x4b9edc
  665fb1:	mov    edx,eax
  665fb3:	lea    rax,[rbp-0x350]
  665fba:	lea    rsi,[rip+0xd44e3b]        # 0x13aadfc ; '%d'
  665fc1:	mov    rdi,rax
  665fc4:	mov    eax,0x0
  665fc9:	call   0x44bfb8
  665fce:	mov    rax,QWORD PTR [rbp-0x238]
  665fd5:	mov    edx,DWORD PTR [rax+0x2]
  665fd8:	mov    rax,QWORD PTR [rbp-0x230]
  665fdf:	lea    rbx,[rax+0x875a8]
  665fe6:	lea    rcx,[rbp-0x350]
  665fed:	mov    eax,DWORD PTR [rbp-0x85c]
  665ff3:	mov    r9d,0x0
  665ff9:	mov    r8,rcx
  665ffc:	mov    ecx,edx
  665ffe:	mov    edx,eax
  666000:	mov    esi,0x0
  666005:	mov    rdi,rbx
  666008:	call   0xa70024
  66600d:	jmp    0x66812f
  666012:	mov    rax,QWORD PTR [rbp-0x238]
  666019:	movzx  eax,BYTE PTR [rax+0x3]
  66601d:	movzx  ecx,al
  666020:	mov    rax,QWORD PTR [rbp-0x238]
  666027:	movzx  eax,BYTE PTR [rax+0x2]
  66602b:	movzx  edx,al
  66602e:	mov    rax,QWORD PTR [rbp-0x230]
  666035:	mov    rsi,rax
  666038:	mov    rax,QWORD PTR [rip+0x1828489]        # 0x1e8e4c8 ; reloc g_GlobalVariable @ 0x1f67ea0
  66603f:	lea    rdi,[rax+0x1309e8]
  666046:	call   0x97a726
  66604b:	jmp    0x66812f
  666050:	mov    rax,QWORD PTR [rbp-0x230]
  666057:	mov    rsi,rax
  66605a:	mov    rax,QWORD PTR [rip+0x1828467]        # 0x1e8e4c8 ; reloc g_GlobalVariable @ 0x1f67ea0
  666061:	lea    rdi,[rax+0x1309e8]
  666068:	call   0x97a55c
  66606d:	jmp    0x66812f
  666072:	mov    rax,QWORD PTR [rbp-0x238]
  666079:	mov    eax,DWORD PTR [rax+0x2]
  66607c:	mov    DWORD PTR [rbp-0x154],eax
  666082:	mov    eax,DWORD PTR [rbp-0x154]
  666088:	mov    r8d,0x0
  66608e:	mov    ecx,0x1
  666093:	mov    edx,0x1
  666098:	mov    esi,eax
  66609a:	mov    rax,QWORD PTR [rip+0x182787f]        # 0x1e8d920 ; reloc g_SkillManager @ 0x274d3e0
  6660a1:	mov    rdi,rax
  6660a4:	call   0x6c0140
  6660a9:	mov    QWORD PTR [rbp-0x150],rax
  6660b0:	cmp    QWORD PTR [rbp-0x150],0x0
  6660b8:	je     0x6680bc
  6660be:	mov    rax,QWORD PTR [rbp-0x150]
  6660c5:	mov    rax,QWORD PTR [rax]
  6660c8:	add    rax,0x30
  6660cc:	mov    rbx,QWORD PTR [rax]
  6660cf:	lea    r12,[rbp-0x850]
  6660d6:	mov    rax,QWORD PTR [rbp-0x230]
  6660dd:	mov    rdi,rax
  6660e0:	call   0x4dcef4
  6660e5:	movsxd rdx,eax
  6660e8:	mov    rax,QWORD PTR [rbp-0x150]
  6660ef:	mov    rcx,r12
  6660f2:	mov    esi,0x6
  6660f7:	mov    rdi,rax
  6660fa:	call   rbx
  6660fc:	mov    DWORD PTR [rbp-0x148],eax
  666102:	mov    ecx,DWORD PTR [rbp-0x148]
  666108:	lea    rdx,[rbp-0x850]
  66610f:	mov    rax,QWORD PTR [rbp-0x230]
  666116:	mov    rsi,rax
  666119:	mov    rax,QWORD PTR [rip+0x18268c8]        # 0x1e8c9e8 ; reloc g_GlobalFunction @ 0x210aec0
  666120:	lea    rdi,[rax+0x2950]
  666127:	call   0x650458
  66612c:	jmp    0x66812f
  666131:	mov    rax,QWORD PTR [rbp-0x238]
  666138:	mov    eax,DWORD PTR [rax+0x2]
  66613b:	mov    rdx,QWORD PTR [rbp-0x230]
  666142:	add    rdx,0x3a8
  666149:	mov    esi,eax
  66614b:	mov    rdi,rdx
  66614e:	call   0x765e16
  666153:	mov    DWORD PTR [rbp-0x144],eax
  666159:	cmp    DWORD PTR [rbp-0x144],0x0
  666160:	jle    0x6680bf
  666166:	mov    eax,DWORD PTR [rbp-0x144]
  66616c:	mov    rcx,QWORD PTR [rbp-0x230]
  666173:	movsxd rdx,eax
  666176:	mov    rax,rdx
  666179:	shl    rax,0x2
  66617d:	add    rax,rdx
  666180:	shl    rax,0x2
  666184:	lea    rax,[rcx+rax*1]
  666188:	add    rax,0x640
  66618e:	mov    edx,DWORD PTR [rax+0x10]
  666191:	mov    rax,QWORD PTR [rbp-0x230]
  666198:	mov    r9d,0x0
  66619e:	mov    r8d,edx
  6661a1:	lea    rcx,[rip+0xd44c57]        # 0x13aadff ; 'OnTransform'
  6661a8:	lea    rdx,[rip+0xd44c61]        # 0x13aae10
  6661af:	mov    rsi,rax
  6661b2:	mov    rax,QWORD PTR [rip+0x182682f]        # 0x1e8c9e8 ; reloc g_GlobalFunction @ 0x210aec0
  6661b9:	mov    rdi,rax
  6661bc:	call   0x4b1c86
  6661c1:	jmp    0x66812f
  6661c6:	mov    rax,QWORD PTR [rbp-0x238]
  6661cd:	mov    eax,DWORD PTR [rax+0x2]
  6661d0:	test   eax,eax
  6661d2:	je     0x6661f0
  6661d4:	mov    rax,QWORD PTR [rip+0x18282ed]        # 0x1e8e4c8 ; reloc g_GlobalVariable @ 0x1f67ea0
  6661db:	mov    edx,DWORD PTR [rax+0x1c]
  6661de:	mov    rax,QWORD PTR [rbp-0x230]
  6661e5:	mov    DWORD PTR [rax+0x871a4],edx
  6661eb:	jmp    0x66812f
  6661f0:	mov    rax,QWORD PTR [rbp-0x230]
  6661f7:	mov    DWORD PTR [rax+0x871a4],0x0
  666201:	jmp    0x66812f
  666206:	mov    rax,QWORD PTR [rbp-0x238]
  66620d:	mov    eax,DWORD PTR [rax+0x2]
  666210:	mov    DWORD PTR [rbp-0x140],eax
  666216:	mov    eax,DWORD PTR [rbp-0x140]
  66621c:	shr    eax,0x10
  66621f:	and    eax,0xff
  666224:	mov    DWORD PTR [rbp-0x13c],eax
  66622a:	mov    eax,DWORD PTR [rbp-0x140]
  666230:	shr    eax,0x8
  666233:	and    eax,0xff
  666238:	mov    DWORD PTR [rbp-0x138],eax
  66623e:	mov    eax,DWORD PTR [rbp-0x140]
  666244:	and    eax,0xff
  666249:	mov    DWORD PTR [rbp-0x134],eax
  66624f:	lea    rax,[rbp-0x350]
  666256:	mov    rdi,rax
  666259:	call   0x6725a6
  66625e:	cmp    DWORD PTR [rbp-0x13c],0x0
  666265:	jne    0x666284
  666267:	lea    rax,[rbp-0x350]
  66626e:	mov    edx,0x1f
  666273:	lea    rsi,[rip+0xd44bbd]        # 0x13aae37 ; '_PlayerBattleRankS'
  66627a:	mov    rdi,rax
  66627d:	call   0x44b008
  666282:	jmp    0x6662ac
  666284:	cmp    DWORD PTR [rbp-0x13c],0x1
  66628b:	jne    0x6680c2
  666291:	lea    rax,[rbp-0x350]
  666298:	mov    edx,0x1f
  66629d:	lea    rsi,[rip+0xd44ba6]        # 0x13aae4a ; '_PlayerBattleRankL'
  6662a4:	mov    rdi,rax
  6662a7:	call   0x44b008
  6662ac:	mov    eax,DWORD PTR [rbp-0x138]
  6662b2:	mov    DWORD PTR [rbp-0x330],eax
  6662b8:	mov    eax,DWORD PTR [rbp-0x134]
  6662be:	mov    DWORD PTR [rbp-0x32c],eax
  6662c4:	mov    rdx,QWORD PTR [rbp-0x230]
  6662cb:	lea    rax,[rbp-0x350]
  6662d2:	mov    rsi,rax
  6662d5:	mov    rax,QWORD PTR [rip+0x1826a84]        # 0x1e8cd60 ; reloc g_BattleRankView @ 0x34d4000
  6662dc:	mov    rdi,rax
  6662df:	call   0xa2ce3c
  6662e4:	mov    QWORD PTR [rbp-0x130],rax
  6662eb:	cmp    QWORD PTR [rbp-0x130],0x0
  6662f3:	je     0x6680c5
  6662f9:	lea    rdx,[rbp-0x850]
  666300:	mov    rax,QWORD PTR [rbp-0x130]
  666307:	mov    rsi,rdx
  66630a:	mov    rdi,rax
  66630d:	call   0xa2c976
  666312:	mov    DWORD PTR [rbp-0x124],eax
  666318:	mov    ecx,DWORD PTR [rbp-0x124]
  66631e:	lea    rdx,[rbp-0x850]
  666325:	mov    rax,QWORD PTR [rbp-0x230]
  66632c:	mov    rsi,rax
  66632f:	mov    rax,QWORD PTR [rip+0x18266b2]        # 0x1e8c9e8 ; reloc g_GlobalFunction @ 0x210aec0
  666336:	lea    rdi,[rax+0x2950]
  66633d:	call   0x6505a2
  666342:	jmp    0x66812f
  666347:	mov    rax,QWORD PTR [rbp-0x230]
  66634e:	mov    rdi,rax
  666351:	call   0x4e3452
  666356:	mov    QWORD PTR [rbp-0x120],rax
  66635d:	cmp    QWORD PTR [rbp-0x120],0x0
  666365:	je     0x6680c8
  66636b:	mov    rax,QWORD PTR [rbp-0x238]
  666372:	mov    eax,DWORD PTR [rax+0x2]
  666375:	mov    DWORD PTR [rbp-0x118],eax
  66637b:	mov    DWORD PTR [rbp-0x114],0x0
  666385:	mov    eax,DWORD PTR [rbp-0x118]
  66638b:	mov    rdx,QWORD PTR [rbp-0x230]
  666392:	add    rdx,0x3a8
  666399:	mov    esi,eax
  66639b:	mov    rdi,rdx
  66639e:	call   0x765e16
  6663a3:	mov    DWORD PTR [rbp-0x110],eax
  6663a9:	mov    eax,DWORD PTR [rbp-0x110]
  6663af:	mov    rcx,QWORD PTR [rbp-0x230]
  6663b6:	movsxd rdx,eax
  6663b9:	mov    rax,rdx
  6663bc:	shl    rax,0x2
  6663c0:	add    rax,rdx
  6663c3:	shl    rax,0x2
  6663c7:	lea    rax,[rcx+rax*1]
  6663cb:	add    rax,0x640
  6663d1:	mov    eax,DWORD PTR [rax+0x10]
  6663d4:	mov    DWORD PTR [rbp-0x10c],eax
  6663da:	cmp    DWORD PTR [rbp-0x10c],0x0
  6663e1:	jle    0x6680cb
  6663e7:	mov    rax,QWORD PTR [rip+0x18280da]        # 0x1e8e4c8 ; reloc g_GlobalVariable @ 0x1f67ea0
  6663ee:	mov    rax,QWORD PTR [rax+0x12a9f8]
  6663f5:	mov    edx,DWORD PTR [rbp-0x10c]
  6663fb:	mov    esi,edx
  6663fd:	mov    rdi,rax
  666400:	call   0x4f3e80
  666405:	mov    QWORD PTR [rbp-0x108],rax
  66640c:	cmp    QWORD PTR [rbp-0x108],0x0
  666414:	je     0x6680ce
  66641a:	lea    rdi,[rip+0xd44a3f]        # 0x13aae60 ; '\\script\\item\\item_billing\\qiankunfu.lua'
  666421:	call   0xf5680b
  666426:	mov    DWORD PTR [rbp-0x100],eax
  66642c:	mov    rax,QWORD PTR [rbp-0x108]
  666433:	mov    esi,0x40
  666438:	mov    rdi,rax
  66643b:	call   0x4b9f1c
  666440:	test   eax,eax
  666442:	setne  al
  666445:	test   al,al
  666447:	je     0x666480
  666449:	mov    rax,QWORD PTR [rbp-0x230]
  666450:	mov    edx,DWORD PTR [rbp-0x100]
  666456:	mov    r9d,0x0
  66645c:	mov    r8d,0x0
  666462:	lea    rcx,[rip+0xd44a1f]        # 0x13aae88 ; 'OnItemLock'
  666469:	mov    rsi,rax
  66646c:	mov    rax,QWORD PTR [rip+0x1826575]        # 0x1e8c9e8 ; reloc g_GlobalFunction @ 0x210aec0
  666473:	mov    rdi,rax
  666476:	call   0x4b1dae
  66647b:	jmp    0x66812f
  666480:	mov    rax,QWORD PTR [rbp-0x108]
  666487:	mov    esi,0x20
  66648c:	mov    rdi,rax
  66648f:	call   0x4b9f1c
  666494:	mov    ebx,eax
  666496:	mov    rax,QWORD PTR [rbp-0x108]
  66649d:	mov    rdi,rax
  6664a0:	call   0x4b9edc
  6664a5:	mov    rsi,QWORD PTR [rbp-0x230]
  6664ac:	mov    edx,DWORD PTR [rbp-0x100]
  6664b2:	mov    DWORD PTR [rsp+0x8],ebx
  6664b6:	mov    DWORD PTR [rsp],eax
  6664b9:	lea    r9,[rip+0xd44481]        # 0x13aa941 ; 'dd'
  6664c0:	mov    r8d,0x1
  6664c6:	lea    rcx,[rip+0xd449c6]        # 0x13aae93 ; 'OnBindCheck'
  6664cd:	mov    rax,QWORD PTR [rip+0x1826514]        # 0x1e8c9e8 ; reloc g_GlobalFunction @ 0x210aec0
  6664d4:	mov    rdi,rax
  6664d7:	mov    eax,0x0
  6664dc:	call   0x4b223a
  6664e1:	mov    DWORD PTR [rbp-0x114],eax
  6664e7:	cmp    DWORD PTR [rbp-0x114],0x0
  6664ee:	je     0x6680d1
  6664f4:	mov    rax,QWORD PTR [rbp-0x120]
  6664fb:	mov    eax,DWORD PTR [rax+0x1110]
  666501:	cmp    eax,0x1
  666504:	jne    0x6680d4
  66650a:	mov    rax,QWORD PTR [rbp-0x108]
  666511:	mov    edx,0x1
  666516:	mov    esi,0x20
  66651b:	mov    rdi,rax
  66651e:	call   0x74cee6
  666523:	mov    eax,DWORD PTR [rbp-0x110]
  666529:	mov    rcx,QWORD PTR [rbp-0x230]
  666530:	movsxd rdx,eax
  666533:	mov    rax,rdx
  666536:	shl    rax,0x2
  66653a:	add    rax,rdx
  66653d:	shl    rax,0x2
  666541:	lea    rax,[rcx+rax*1]
  666545:	add    rax,0x640
  66654b:	mov    r13d,DWORD PTR [rax+0x1c]
  66654f:	mov    eax,DWORD PTR [rbp-0x110]
  666555:	mov    rcx,QWORD PTR [rbp-0x230]
  66655c:	movsxd rdx,eax
  66655f:	mov    rax,rdx
  666562:	shl    rax,0x2
  666566:	add    rax,rdx
  666569:	shl    rax,0x2
  66656d:	lea    rax,[rcx+rax*1]
  666571:	add    rax,0x640
  666577:	mov    r12d,DWORD PTR [rax+0x18]
  66657b:	mov    eax,DWORD PTR [rbp-0x110]
  666581:	mov    rcx,QWORD PTR [rbp-0x230]
  666588:	movsxd rdx,eax
  66658b:	mov    rax,rdx
  66658e:	shl    rax,0x2
  666592:	add    rax,rdx
  666595:	shl    rax,0x2
  666599:	lea    rax,[rcx+rax*1]
  66659d:	add    rax,0x640
  6665a3:	mov    ebx,DWORD PTR [rax+0x14]
  6665a6:	mov    rax,QWORD PTR [rbp-0x108]
  6665ad:	mov    rdi,rax
  6665b0:	call   0x4b9edc
  6665b5:	mov    rdx,QWORD PTR [rbp-0x230]
  6665bc:	mov    DWORD PTR [rsp+0x8],0x0
  6665c4:	mov    DWORD PTR [rsp],0x1
  6665cb:	mov    r9,rdx
  6665ce:	mov    r8d,r13d
  6665d1:	mov    ecx,r12d
  6665d4:	mov    edx,ebx
  6665d6:	mov    esi,eax
  6665d8:	mov    rax,QWORD PTR [rip+0x1826409]        # 0x1e8c9e8 ; reloc g_GlobalFunction @ 0x210aec0
  6665df:	lea    rdi,[rax+0x2950]
  6665e6:	call   0x64b422
  6665eb:	jmp    0x66812f
  6665f0:	mov    rax,QWORD PTR [rbp-0x238]
  6665f7:	mov    eax,DWORD PTR [rax+0x2]
  6665fa:	mov    DWORD PTR [rbp-0xfc],eax
  666600:	mov    eax,DWORD PTR [rbp-0xfc]
  666606:	mov    rdx,QWORD PTR [rbp-0x230]
  66660d:	add    rdx,0x3a8
  666614:	mov    esi,eax
  666616:	mov    rdi,rdx
  666619:	call   0x765e16
  66661e:	mov    DWORD PTR [rbp-0xf8],eax
  666624:	mov    eax,DWORD PTR [rbp-0xf8]
  66662a:	mov    rcx,QWORD PTR [rbp-0x230]
  666631:	movsxd rdx,eax
  666634:	mov    rax,rdx
  666637:	shl    rax,0x2
  66663b:	add    rax,rdx
  66663e:	shl    rax,0x2
  666642:	lea    rax,[rcx+rax*1]
  666646:	add    rax,0x640
  66664c:	mov    eax,DWORD PTR [rax+0x10]
  66664f:	mov    DWORD PTR [rbp-0xf4],eax
  666655:	cmp    DWORD PTR [rbp-0xf4],0x0
  66665c:	jle    0x6680d7
  666662:	mov    rax,QWORD PTR [rip+0x1827e5f]        # 0x1e8e4c8 ; reloc g_GlobalVariable @ 0x1f67ea0
  666669:	mov    rax,QWORD PTR [rax+0x12a9f8]
  666670:	mov    edx,DWORD PTR [rbp-0xf4]
  666676:	mov    esi,edx
  666678:	mov    rdi,rax
  66667b:	call   0x4f3e80
  666680:	mov    QWORD PTR [rbp-0xf0],rax
  666687:	cmp    QWORD PTR [rbp-0xf0],0x0
  66668f:	je     0x6680da
  666695:	mov    rax,QWORD PTR [rbp-0xf0]
  66669c:	mov    ecx,0x0
  6666a1:	mov    edx,0x0
  6666a6:	mov    esi,0x8
  6666ab:	mov    rdi,rax
  6666ae:	call   0x74df46
  6666b3:	test   eax,eax
  6666b5:	setne  al
  6666b8:	test   al,al
  6666ba:	je     0x6680dd
  6666c0:	mov    rax,QWORD PTR [rbp-0x238]
  6666c7:	movzx  eax,BYTE PTR [rax+0x1]
  6666cb:	cmp    al,0x29
  6666cd:	jne    0x666782
  6666d3:	mov    rax,QWORD PTR [rbp-0xf0]
  6666da:	mov    rdi,rax
  6666dd:	call   0x74d11a
  6666e2:	movzx  eax,BYTE PTR [rax]
  6666e5:	test   al,al
  6666e7:	setne  al
  6666ea:	test   al,al
  6666ec:	je     0x666724
  6666ee:	mov    rax,QWORD PTR [rbp-0x228]
  6666f5:	lea    rbx,[rax+0xac]
  6666fc:	mov    rax,QWORD PTR [rbp-0xf0]
  666703:	mov    rdi,rax
  666706:	call   0x74d11a
  66670b:	mov    rsi,rbx
  66670e:	mov    rdi,rax
  666711:	call   0x44bc18
  666716:	test   eax,eax
  666718:	setne  al
  66671b:	test   al,al
  66671d:	je     0x666745
  66671f:	jmp    0x66812f
  666724:	mov    rax,QWORD PTR [rbp-0xf0]
  66672b:	mov    esi,0x40
  666730:	mov    rdi,rax
  666733:	call   0x4b9f1c
  666738:	test   eax,eax
  66673a:	setne  al
  66673d:	test   al,al
  66673f:	jne    0x6680e0
  666745:	mov    rax,QWORD PTR [rbp-0x228]
  66674c:	movzx  eax,WORD PTR [rax+0xd6]
  666753:	cmp    ax,0x45
  666757:	jle    0x6680e3
  66675d:	mov    rax,QWORD PTR [rbp-0x228]
  666764:	lea    rcx,[rax+0xac]
  66676b:	mov    rax,QWORD PTR [rbp-0xf0]
  666772:	mov    edx,0x0
  666777:	mov    rsi,rcx
  66677a:	mov    rdi,rax
  66677d:	call   0x74d0ca
  666782:	mov    rdx,QWORD PTR [rbp-0xf0]
  666789:	mov    rax,QWORD PTR [rbp-0x230]
  666790:	mov    r8,rdx
  666793:	mov    ecx,0x0
  666798:	mov    rdx,rax
  66679b:	mov    esi,0x0
  6667a0:	mov    rax,QWORD PTR [rip+0x1827d21]        # 0x1e8e4c8 ; reloc g_GlobalVariable @ 0x1f67ea0
  6667a7:	lea    rdi,[rax+0x1a2ea8]
  6667ae:	call   0xb03710
  6667b3:	mov    rax,QWORD PTR [rbp-0x230]
  6667ba:	add    rax,0x874f8
  6667c0:	mov    rdi,rax
  6667c3:	call   0x54aec6
  6667c8:	mov    DWORD PTR [rbp-0xe4],eax
  6667ce:	mov    rax,QWORD PTR [rbp-0x230]
  6667d5:	lea    rdx,[rax+0x874f8]
  6667dc:	mov    rax,QWORD PTR [rbp-0xf0]
  6667e3:	mov    rsi,rax
  6667e6:	mov    rdi,rdx
  6667e9:	call   0xa255de
  6667ee:	mov    rax,QWORD PTR [rbp-0x230]
  6667f5:	lea    rdx,[rax+0x874f8]
  6667fc:	mov    rax,QWORD PTR [rbp-0x230]
  666803:	mov    rsi,rax
  666806:	mov    rdi,rdx
  666809:	call   0xa25588
  66680e:	mov    DWORD PTR [rbp-0xe0],eax
  666814:	cmp    DWORD PTR [rbp-0xe4],0x0
  66681b:	je     0x6668fe
  666821:	mov    rax,QWORD PTR [rbp-0x230]
  666828:	mov    rdi,rax
  66682b:	call   0x4e3452
  666830:	mov    QWORD PTR [rbp-0xd8],rax
  666837:	cmp    QWORD PTR [rbp-0xd8],0x0
  66683f:	je     0x6668fe
  666845:	mov    rax,QWORD PTR [rbp-0x238]
  66684c:	movzx  eax,BYTE PTR [rax+0x1]
  666850:	cmp    al,0x29
  666852:	jne    0x6668aa
  666854:	mov    rax,QWORD PTR [rbp-0xf0]
  66685b:	mov    rdi,rax
  66685e:	call   0x74d0b6
  666863:	mov    rdx,QWORD PTR [rbp-0xd8]
  66686a:	lea    rcx,[rdx+0xac]
  666871:	mov    rdx,QWORD PTR [rbp-0x230]
  666878:	add    rdx,0x380
  66687f:	mov    r9,rax
  666882:	mov    r8,rcx
  666885:	mov    rcx,rdx
  666888:	lea    rdx,[rip+0xd44611]        # 0x13aaea0 ; '[UnforceUnlock] [acc: %s] [rolename: %s] [Sign Item:%s]'
  66688f:	mov    esi,0x1
  666894:	mov    rax,QWORD PTR [rip+0x182726d]        # 0x1e8db08 ; reloc g_PlayerActionLog @ 0x2154a80
  66689b:	mov    rdi,rax
  66689e:	mov    eax,0x0
  6668a3:	call   0xf5f756
  6668a8:	jmp    0x6668fe
  6668aa:	mov    rax,QWORD PTR [rbp-0xf0]
  6668b1:	mov    rdi,rax
  6668b4:	call   0x74d0b6
  6668b9:	mov    rdx,QWORD PTR [rbp-0xd8]
  6668c0:	lea    rcx,[rdx+0xac]
  6668c7:	mov    rdx,QWORD PTR [rbp-0x230]
  6668ce:	add    rdx,0x380
  6668d5:	mov    r9,rax
  6668d8:	mov    r8,rcx
  6668db:	mov    rcx,rdx
  6668de:	lea    rdx,[rip+0xd445f3]        # 0x13aaed8 ; '[UnforceUnlock] [acc: %s] [rolename: %s] [Lock Item:%s]'
  6668e5:	mov    esi,0x1
  6668ea:	mov    rax,QWORD PTR [rip+0x1827217]        # 0x1e8db08 ; reloc g_PlayerActionLog @ 0x2154a80
  6668f1:	mov    rdi,rax
  6668f4:	mov    eax,0x0
  6668f9:	call   0xf5f756
  6668fe:	mov    QWORD PTR [rbp-0x350],0x0
  666909:	lea    rbx,[rbp-0x348]
  666910:	mov    eax,0x0
  666915:	mov    edx,0x1f
  66691a:	mov    rdi,rbx
  66691d:	mov    rcx,rdx
  666920:	rep stos QWORD PTR es:[rdi],rax
  666923:	mov    rax,QWORD PTR [rbp-0xf0]
  66692a:	mov    r14d,DWORD PTR [rax+0x570]
  666931:	mov    rax,QWORD PTR [rbp-0xf0]
  666938:	mov    rdi,rax
  66693b:	call   0x74cfbe
  666940:	mov    r13d,eax
  666943:	mov    rax,QWORD PTR [rbp-0xf0]
  66694a:	mov    rdi,rax
  66694d:	call   0x74cf86
  666952:	mov    r12d,eax
  666955:	mov    rax,QWORD PTR [rbp-0xf0]
  66695c:	mov    rdi,rax
  66695f:	call   0x74cf50
  666964:	mov    ebx,eax
  666966:	mov    rax,QWORD PTR [rbp-0xf0]
  66696d:	mov    rdi,rax
  666970:	call   0x74d0b6
  666975:	mov    rdx,rax
  666978:	mov    rax,QWORD PTR [rbp-0x230]
  66697f:	mov    rax,QWORD PTR [rax+0x180]
  666986:	lea    rsi,[rax+0xac]
  66698d:	mov    rax,QWORD PTR [rbp-0x230]
  666994:	lea    rcx,[rax+0x380]
  66699b:	lea    rax,[rbp-0x350]
  6669a2:	mov    DWORD PTR [rsp+0x18],r14d
  6669a7:	mov    DWORD PTR [rsp+0x10],r13d
  6669ac:	mov    DWORD PTR [rsp+0x8],r12d
  6669b1:	mov    DWORD PTR [rsp],ebx
  6669b4:	mov    r9,rdx
  6669b7:	mov    r8,rsi
  6669ba:	lea    rdx,[rip+0xd4454f]        # 0x13aaf10 ; 'Lock Item'
  6669c1:	lea    rsi,[rip+0xd44558]        # 0x13aaf20 ; '[op: %s] [account: %s] [rolename: %s] [opobj: %s] [G:%d D:%d P:%d Seed:%d]'
  6669c8:	mov    rdi,rax
  6669cb:	mov    eax,0x0
  6669d0:	call   0x44bfb8
  6669d5:	lea    rax,[rbp-0x350]
  6669dc:	mov    ecx,0xffffffff
  6669e1:	mov    rdx,rax
  6669e4:	mov    esi,0x1
  6669e9:	mov    rax,QWORD PTR [rip+0x1826f08]        # 0x1e8d8f8 ; reloc g_ScriptLogFile @ 0x21110a0
  6669f0:	mov    rdi,rax
  6669f3:	call   0xf5f342
  6669f8:	mov    DWORD PTR [rbp-0xdc],0x0
  666a02:	cmp    DWORD PTR [rbp-0xe0],0x0
  666a09:	jle    0x666a4c
  666a0b:	mov    eax,DWORD PTR [rbp-0xe0]
  666a11:	shl    eax,0x10
  666a14:	or     eax,0x4
  666a17:	mov    DWORD PTR [rbp-0xdc],eax
  666a1d:	mov    rax,QWORD PTR [rbp-0x230]
  666a24:	mov    eax,DWORD PTR [rax+0x2fc]
  666a2a:	mov    edx,DWORD PTR [rbp-0xdc]
  666a30:	mov    ecx,edx
  666a32:	mov    edx,0x2b
  666a37:	mov    esi,eax
  666a39:	mov    rax,QWORD PTR [rip+0x1825fa8]        # 0x1e8c9e8 ; reloc g_GlobalFunction @ 0x210aec0
  666a40:	lea    rdi,[rax+0x2950]
  666a47:	call   0x64f77a
  666a4c:	mov    rax,QWORD PTR [rbp-0x230]
  666a53:	add    rax,0x874f8
  666a59:	mov    rdi,rax
  666a5c:	call   0xa259aa
  666a61:	mov    DWORD PTR [rbp-0xe0],eax
  666a67:	mov    edx,DWORD PTR [rbp-0xe0]
  666a6d:	mov    rax,QWORD PTR [rbp-0x230]
  666a74:	mov    esi,0x4000000
  666a79:	mov    rdi,rax
  666a7c:	call   0x4dcea8
  666a81:	mov    eax,DWORD PTR [rbp-0xe0]
  666a87:	shl    eax,0x10
  666a8a:	or     eax,0x7
  666a8d:	mov    DWORD PTR [rbp-0xdc],eax
  666a93:	mov    rax,QWORD PTR [rbp-0x230]
  666a9a:	mov    eax,DWORD PTR [rax+0x2fc]
  666aa0:	mov    edx,DWORD PTR [rbp-0xdc]
  666aa6:	mov    ecx,edx
  666aa8:	mov    edx,0x2b
  666aad:	mov    esi,eax
  666aaf:	mov    rax,QWORD PTR [rip+0x1825f32]        # 0x1e8c9e8 ; reloc g_GlobalFunction @ 0x210aec0
  666ab6:	lea    rdi,[rax+0x2950]
  666abd:	call   0x64f77a
  666ac2:	mov    rax,QWORD PTR [rbp-0xf0]
  666ac9:	mov    rdi,rax
  666acc:	call   0x4b9eca
  666ad1:	mov    edx,eax
  666ad3:	mov    rax,QWORD PTR [rbp-0x230]
  666ada:	mov    eax,DWORD PTR [rax+0x2fc]
  666ae0:	mov    ecx,edx
  666ae2:	mov    edx,0x2d
  666ae7:	mov    esi,eax
  666ae9:	mov    rax,QWORD PTR [rip+0x1825ef8]        # 0x1e8c9e8 ; reloc g_GlobalFunction @ 0x210aec0
  666af0:	lea    rdi,[rax+0x2950]
  666af7:	call   0x64f77a
  666afc:	mov    rax,QWORD PTR [rbp-0xf0]
  666b03:	mov    edx,0x1
  666b08:	mov    esi,0x40
  666b0d:	mov    rdi,rax
  666b10:	call   0x74cee6
  666b15:	mov    rax,QWORD PTR [rbp-0xf0]
  666b1c:	mov    edx,0x0
  666b21:	mov    esi,0x80
  666b26:	mov    rdi,rax
  666b29:	call   0x74cee6
  666b2e:	mov    eax,DWORD PTR [rbp-0xf8]
  666b34:	mov    rcx,QWORD PTR [rbp-0x230]
  666b3b:	movsxd rdx,eax
  666b3e:	mov    rax,rdx
  666b41:	shl    rax,0x2
  666b45:	add    rax,rdx
  666b48:	shl    rax,0x2
  666b4c:	lea    rax,[rcx+rax*1]
  666b50:	add    rax,0x640
  666b56:	mov    ebx,DWORD PTR [rax+0x1c]
  666b59:	mov    eax,DWORD PTR [rbp-0xf8]
  666b5f:	mov    rcx,QWORD PTR [rbp-0x230]
  666b66:	movsxd rdx,eax
  666b69:	mov    rax,rdx
  666b6c:	shl    rax,0x2
  666b70:	add    rax,rdx
  666b73:	shl    rax,0x2
  666b77:	lea    rax,[rcx+rax*1]
  666b7b:	add    rax,0x640
  666b81:	mov    ecx,DWORD PTR [rax+0x18]
  666b84:	mov    eax,DWORD PTR [rbp-0xf8]
  666b8a:	mov    rsi,QWORD PTR [rbp-0x230]
  666b91:	movsxd rdx,eax
  666b94:	mov    rax,rdx
  666b97:	shl    rax,0x2
  666b9b:	add    rax,rdx
  666b9e:	shl    rax,0x2
  666ba2:	lea    rax,[rsi+rax*1]
  666ba6:	add    rax,0x640
  666bac:	mov    edx,DWORD PTR [rax+0x14]
  666baf:	mov    rsi,QWORD PTR [rbp-0x230]
  666bb6:	mov    eax,DWORD PTR [rbp-0xf4]
  666bbc:	mov    DWORD PTR [rsp+0x8],0x0
  666bc4:	mov    DWORD PTR [rsp],0x1
  666bcb:	mov    r9,rsi
  666bce:	mov    r8d,ebx
  666bd1:	mov    esi,eax
  666bd3:	mov    rax,QWORD PTR [rip+0x1825e0e]        # 0x1e8c9e8 ; reloc g_GlobalFunction @ 0x210aec0
  666bda:	lea    rdi,[rax+0x2950]
  666be1:	call   0x64b422
  666be6:	jmp    0x66812f
  666beb:	mov    rax,QWORD PTR [rbp-0x230]
  666bf2:	mov    esi,0x2000000
  666bf7:	mov    rdi,rax
  666bfa:	call   0x4d49b8
  666bff:	test   eax,eax
  666c01:	sete   al
  666c04:	test   al,al
  666c06:	je     0x666c46
  666c08:	mov    DWORD PTR [rbp-0xb4],0x6
  666c12:	mov    rax,QWORD PTR [rbp-0x230]
  666c19:	mov    eax,DWORD PTR [rax+0x2fc]
  666c1f:	mov    edx,DWORD PTR [rbp-0xb4]
  666c25:	mov    ecx,edx
  666c27:	mov    edx,0x2b
  666c2c:	mov    esi,eax
  666c2e:	mov    rax,QWORD PTR [rip+0x1825db3]        # 0x1e8c9e8 ; reloc g_GlobalFunction @ 0x210aec0
  666c35:	lea    rdi,[rax+0x2950]
  666c3c:	call   0x64f77a
  666c41:	jmp    0x66812f
  666c46:	mov    rax,QWORD PTR [rbp-0x238]
  666c4d:	mov    eax,DWORD PTR [rax+0x2]
  666c50:	mov    DWORD PTR [rbp-0xcc],eax
  666c56:	mov    eax,DWORD PTR [rbp-0xcc]
  666c5c:	mov    rdx,QWORD PTR [rbp-0x230]
  666c63:	add    rdx,0x3a8
  666c6a:	mov    esi,eax
  666c6c:	mov    rdi,rdx
  666c6f:	call   0x765e16
  666c74:	mov    DWORD PTR [rbp-0xc8],eax
  666c7a:	mov    eax,DWORD PTR [rbp-0xc8]
  666c80:	mov    rcx,QWORD PTR [rbp-0x230]
  666c87:	movsxd rdx,eax
  666c8a:	mov    rax,rdx
  666c8d:	shl    rax,0x2
  666c91:	add    rax,rdx
  666c94:	shl    rax,0x2
  666c98:	lea    rax,[rcx+rax*1]
  666c9c:	add    rax,0x640
  666ca2:	mov    eax,DWORD PTR [rax+0x10]
  666ca5:	mov    DWORD PTR [rbp-0xc4],eax
  666cab:	cmp    DWORD PTR [rbp-0xc4],0x0
  666cb2:	jle    0x6680e6
  666cb8:	mov    rax,QWORD PTR [rip+0x1827809]        # 0x1e8e4c8 ; reloc g_GlobalVariable @ 0x1f67ea0
  666cbf:	mov    rax,QWORD PTR [rax+0x12a9f8]
  666cc6:	mov    edx,DWORD PTR [rbp-0xc4]
  666ccc:	mov    esi,edx
  666cce:	mov    rdi,rax
  666cd1:	call   0x4f3e80
  666cd6:	mov    QWORD PTR [rbp-0xc0],rax
  666cdd:	cmp    QWORD PTR [rbp-0xc0],0x0
  666ce5:	je     0x666d1e
  666ce7:	mov    rax,QWORD PTR [rbp-0xc0]
  666cee:	mov    esi,0x40
  666cf3:	mov    rdi,rax
  666cf6:	call   0x4b9f1c
  666cfb:	test   eax,eax
  666cfd:	je     0x666d1e
  666cff:	mov    rax,QWORD PTR [rbp-0xc0]
  666d06:	mov    esi,0x80
  666d0b:	mov    rdi,rax
  666d0e:	call   0x4b9f1c
  666d13:	test   eax,eax
  666d15:	jne    0x666d1e
  666d17:	mov    eax,0x1
  666d1c:	jmp    0x666d23
  666d1e:	mov    eax,0x0
  666d23:	test   al,al
  666d25:	je     0x6680e9
  666d2b:	mov    rax,QWORD PTR [rbp-0xc0]
  666d32:	mov    rdi,rax
  666d35:	call   0x74d11a
  666d3a:	mov    QWORD PTR [rbp-0xb0],rax
  666d41:	cmp    QWORD PTR [rbp-0xb0],0x0
  666d49:	je     0x666d7d
  666d4b:	mov    rax,QWORD PTR [rbp-0xb0]
  666d52:	movzx  eax,BYTE PTR [rax]
  666d55:	test   al,al
  666d57:	je     0x666d7d
  666d59:	mov    rax,QWORD PTR [rbp-0x228]
  666d60:	lea    rdx,[rax+0xac]
  666d67:	mov    rax,QWORD PTR [rbp-0xb0]
  666d6e:	mov    rsi,rdx
  666d71:	mov    rdi,rax
  666d74:	call   0x44bc18
  666d79:	test   eax,eax
  666d7b:	jne    0x666da8
  666d7d:	mov    rax,QWORD PTR [rbp-0x230]
  666d84:	lea    rdx,[rax+0x874f8]
  666d8b:	mov    rax,QWORD PTR [rbp-0xc0]
  666d92:	mov    rsi,rax
  666d95:	mov    rdi,rdx
  666d98:	call   0xa257f2
  666d9d:	test   eax,eax
  666d9f:	je     0x666da8
  666da1:	mov    eax,0x1
  666da6:	jmp    0x666dad
  666da8:	mov    eax,0x0
  666dad:	test   al,al
  666daf:	je     0x6680ec
  666db5:	mov    rax,QWORD PTR [rbp-0x230]
  666dbc:	mov    edx,0x1
  666dc1:	mov    esi,0x4000000
  666dc6:	mov    rdi,rax
  666dc9:	call   0x4dcea8
  666dce:	mov    DWORD PTR [rbp-0xa4],0x10007
  666dd8:	mov    rax,QWORD PTR [rbp-0x230]
  666ddf:	mov    eax,DWORD PTR [rax+0x2fc]
  666de5:	mov    edx,DWORD PTR [rbp-0xa4]
  666deb:	mov    ecx,edx
  666ded:	mov    edx,0x2b
  666df2:	mov    esi,eax
  666df4:	mov    rax,QWORD PTR [rip+0x1825bed]        # 0x1e8c9e8 ; reloc g_GlobalFunction @ 0x210aec0
  666dfb:	lea    rdi,[rax+0x2950]
  666e02:	call   0x64f77a
  666e07:	mov    QWORD PTR [rbp-0x350],0x0
  666e12:	lea    rbx,[rbp-0x348]
  666e19:	mov    eax,0x0
  666e1e:	mov    edx,0x1f
  666e23:	mov    rdi,rbx
  666e26:	mov    rcx,rdx
  666e29:	rep stos QWORD PTR es:[rdi],rax
  666e2c:	mov    rax,QWORD PTR [rbp-0xc0]
  666e33:	mov    r14d,DWORD PTR [rax+0x570]
  666e3a:	mov    rax,QWORD PTR [rbp-0xc0]
  666e41:	mov    rdi,rax
  666e44:	call   0x74cfbe
  666e49:	mov    r13d,eax
  666e4c:	mov    rax,QWORD PTR [rbp-0xc0]
  666e53:	mov    rdi,rax
  666e56:	call   0x74cf86
  666e5b:	mov    r12d,eax
  666e5e:	mov    rax,QWORD PTR [rbp-0xc0]
  666e65:	mov    rdi,rax
  666e68:	call   0x74cf50
  666e6d:	mov    ebx,eax
  666e6f:	mov    rax,QWORD PTR [rbp-0xc0]
  666e76:	mov    rdi,rax
  666e79:	call   0x74d0b6
  666e7e:	mov    rdx,rax
  666e81:	mov    rax,QWORD PTR [rbp-0x230]
  666e88:	mov    rax,QWORD PTR [rax+0x180]
  666e8f:	lea    rsi,[rax+0xac]
  666e96:	mov    rax,QWORD PTR [rbp-0x230]
  666e9d:	lea    rcx,[rax+0x380]
  666ea4:	lea    rax,[rbp-0x350]
  666eab:	mov    DWORD PTR [rsp+0x18],r14d
  666eb0:	mov    DWORD PTR [rsp+0x10],r13d
  666eb5:	mov    DWORD PTR [rsp+0x8],r12d
  666eba:	mov    DWORD PTR [rsp],ebx
  666ebd:	mov    r9,rdx
  666ec0:	mov    r8,rsi
  666ec3:	lea    rdx,[rip+0xd440a1]        # 0x13aaf6b ; 'Prepare UnLock Item'
  666eca:	lea    rsi,[rip+0xd4404f]        # 0x13aaf20 ; '[op: %s] [account: %s] [rolename: %s] [opobj: %s] [G:%d D:%d P:%d Seed:%d]'
  666ed1:	mov    rdi,rax
  666ed4:	mov    eax,0x0
  666ed9:	call   0x44bfb8
  666ede:	lea    rax,[rbp-0x350]
  666ee5:	mov    ecx,0xffffffff
  666eea:	mov    rdx,rax
  666eed:	mov    esi,0x1
  666ef2:	mov    rax,QWORD PTR [rip+0x18269ff]        # 0x1e8d8f8 ; reloc g_ScriptLogFile @ 0x21110a0
  666ef9:	mov    rdi,rax
  666efc:	call   0xf5f342
  666f01:	mov    rax,QWORD PTR [rbp-0xc0]
  666f08:	mov    edx,0x1
  666f0d:	mov    esi,0x80
  666f12:	mov    rdi,rax
  666f15:	call   0x74cee6
  666f1a:	mov    eax,DWORD PTR [rbp-0xc8]
  666f20:	mov    rcx,QWORD PTR [rbp-0x230]
  666f27:	movsxd rdx,eax
  666f2a:	mov    rax,rdx
  666f2d:	shl    rax,0x2
  666f31:	add    rax,rdx
  666f34:	shl    rax,0x2
  666f38:	lea    rax,[rcx+rax*1]
  666f3c:	add    rax,0x640
  666f42:	mov    ebx,DWORD PTR [rax+0x1c]
  666f45:	mov    eax,DWORD PTR [rbp-0xc8]
  666f4b:	mov    rcx,QWORD PTR [rbp-0x230]
  666f52:	movsxd rdx,eax
  666f55:	mov    rax,rdx
  666f58:	shl    rax,0x2
  666f5c:	add    rax,rdx
  666f5f:	shl    rax,0x2
  666f63:	lea    rax,[rcx+rax*1]
  666f67:	add    rax,0x640
  666f6d:	mov    ecx,DWORD PTR [rax+0x18]
  666f70:	mov    eax,DWORD PTR [rbp-0xc8]
  666f76:	mov    rsi,QWORD PTR [rbp-0x230]
  666f7d:	movsxd rdx,eax
  666f80:	mov    rax,rdx
  666f83:	shl    rax,0x2
  666f87:	add    rax,rdx
  666f8a:	shl    rax,0x2
  666f8e:	lea    rax,[rsi+rax*1]
  666f92:	add    rax,0x640
  666f98:	mov    edx,DWORD PTR [rax+0x14]
  666f9b:	mov    rsi,QWORD PTR [rbp-0x230]
  666fa2:	mov    eax,DWORD PTR [rbp-0xc4]
  666fa8:	mov    DWORD PTR [rsp+0x8],0x0
  666fb0:	mov    DWORD PTR [rsp],0x1
  666fb7:	mov    r9,rsi
  666fba:	mov    r8d,ebx
  666fbd:	mov    esi,eax
  666fbf:	mov    rax,QWORD PTR [rip+0x1825a22]        # 0x1e8c9e8 ; reloc g_GlobalFunction @ 0x210aec0
  666fc6:	lea    rdi,[rax+0x2950]
  666fcd:	call   0x64b422
  666fd2:	mov    DWORD PTR [rbp-0xa4],0x1000a
  666fdc:	mov    rax,QWORD PTR [rbp-0x230]
  666fe3:	mov    eax,DWORD PTR [rax+0x2fc]
  666fe9:	mov    edx,DWORD PTR [rbp-0xa4]
  666fef:	mov    ecx,edx
  666ff1:	mov    edx,0x2b
  666ff6:	mov    esi,eax
  666ff8:	mov    rax,QWORD PTR [rip+0x18259e9]        # 0x1e8c9e8 ; reloc g_GlobalFunction @ 0x210aec0
  666fff:	lea    rdi,[rax+0x2950]
  667006:	call   0x64f77a
  66700b:	jmp    0x66812f
  667010:	mov    rax,QWORD PTR [rbp-0x230]
  667017:	mov    rdi,rax
  66701a:	call   0x4e3452
  66701f:	mov    QWORD PTR [rbp-0xa0],rax
  667026:	cmp    QWORD PTR [rbp-0xa0],0x0
  66702e:	je     0x6680ef
  667034:	mov    rax,QWORD PTR [rbp-0x230]
  66703b:	mov    eax,DWORD PTR [rax+0x90bd8]
  667041:	and    eax,0xffff
  667046:	cmp    eax,0x2
  667049:	jne    0x6680f2
  66704f:	lea    rdi,[rip+0xd43f2a]        # 0x13aaf80 ; '\\script\\gongcheng\\city_manage\\manage_head.lua'
  667056:	call   0xf5680b
  66705b:	mov    DWORD PTR [rbp-0x98],eax
  667061:	mov    rax,QWORD PTR [rbp-0x238]
  667068:	mov    eax,DWORD PTR [rax+0x2]
  66706b:	mov    DWORD PTR [rbp-0x94],eax
  667071:	mov    QWORD PTR [rbp-0x90],0x0
  66707c:	mov    rax,QWORD PTR [rip+0x1827445]        # 0x1e8e4c8 ; reloc g_GlobalVariable @ 0x1f67ea0
  667083:	mov    rax,QWORD PTR [rax+0x12a9e0]
  66708a:	mov    edx,DWORD PTR [rbp-0x94]
  667090:	mov    esi,edx
  667092:	mov    rdi,rax
  667095:	call   0x5415d2
  66709a:	mov    DWORD PTR [rbp-0x84],eax
  6670a0:	cmp    DWORD PTR [rbp-0x84],0x0
  6670a7:	jle    0x6670ce
  6670a9:	mov    rax,QWORD PTR [rip+0x1827418]        # 0x1e8e4c8 ; reloc g_GlobalVariable @ 0x1f67ea0
  6670b0:	mov    rax,QWORD PTR [rax+0x12a9e0]
  6670b7:	mov    edx,DWORD PTR [rbp-0x84]
  6670bd:	mov    esi,edx
  6670bf:	mov    rdi,rax
  6670c2:	call   0x4d4f3c
  6670c7:	mov    QWORD PTR [rbp-0x90],rax
  6670ce:	cmp    QWORD PTR [rbp-0x90],0x0
  6670d6:	je     0x6680f5
  6670dc:	mov    rax,QWORD PTR [rbp-0x90]
  6670e3:	mov    rdi,rax
  6670e6:	call   0x4b9edc
  6670eb:	mov    rbx,QWORD PTR [rbp-0x230]
  6670f2:	mov    edx,DWORD PTR [rbp-0x98]
  6670f8:	mov    DWORD PTR [rsp],eax
  6670fb:	lea    r9,[rip+0xd437e1]        # 0x13aa8e3 ; 'd'
  667102:	mov    r8d,0x0
  667108:	lea    rcx,[rip+0xd43e9f]        # 0x13aafae ; 'DoArrest'
  66710f:	mov    rsi,rbx
  667112:	mov    rax,QWORD PTR [rip+0x18258cf]        # 0x1e8c9e8 ; reloc g_GlobalFunction @ 0x210aec0
  667119:	mov    rdi,rax
  66711c:	mov    eax,0x0
  667121:	call   0x4b223a
  667126:	jmp    0x66812f
  66712b:	mov    rax,QWORD PTR [rbp-0x238]
  667132:	mov    eax,DWORD PTR [rax+0x2]
  667135:	mov    rdx,QWORD PTR [rbp-0x230]
  66713c:	add    rdx,0x3a8
  667143:	mov    esi,eax
  667145:	mov    rdi,rdx
  667148:	call   0x76dde0
  66714d:	jmp    0x66812f
  667152:	mov    rax,QWORD PTR [rbp-0x230]
  667159:	add    rax,0x3a8
  66715f:	mov    rdi,rax
  667162:	call   0x76dfc0
  667167:	jmp    0x66812f
  66716c:	lea    rdi,[rip+0xd43e45]        # 0x13aafb8 ; '\\script\\global\\c2s_execute_func.lua'
  667173:	call   0xf5680b
  667178:	mov    DWORD PTR [rbp-0x80],eax
  66717b:	mov    rax,QWORD PTR [rbp-0x238]
  667182:	mov    ecx,DWORD PTR [rax+0x2]
  667185:	mov    rax,QWORD PTR [rbp-0x230]
  66718c:	mov    edx,DWORD PTR [rbp-0x80]
  66718f:	mov    DWORD PTR [rsp],ecx
  667192:	lea    r9,[rip+0xd4374a]        # 0x13aa8e3 ; 'd'
  667199:	mov    r8d,0x0
  66719f:	lea    rcx,[rip+0xd43e36]        # 0x13aafdc ; 'main'
  6671a6:	mov    rsi,rax
  6671a9:	mov    rax,QWORD PTR [rip+0x1825838]        # 0x1e8c9e8 ; reloc g_GlobalFunction @ 0x210aec0
  6671b0:	mov    rdi,rax
  6671b3:	mov    eax,0x0
  6671b8:	call   0x4b223a
  6671bd:	jmp    0x66812f
  6671c2:	mov    rax,QWORD PTR [rbp-0x238]
  6671c9:	mov    eax,DWORD PTR [rax+0x2]
  6671cc:	test   eax,eax
  6671ce:	jne    0x6671e4
  6671d0:	mov    rax,QWORD PTR [rbp-0x230]
  6671d7:	mov    rdi,rax
  6671da:	call   0xab81f0
  6671df:	jmp    0x66812f
  6671e4:	mov    rax,QWORD PTR [rbp-0x230]
  6671eb:	mov    esi,0x0
  6671f0:	mov    rdi,rax
  6671f3:	call   0xab8006
  6671f8:	jmp    0x66812f
  6671fd:	mov    DWORD PTR [rbp-0x7c],0x0
  667204:	mov    rax,QWORD PTR [rbp-0x230]
  66720b:	mov    rdi,rax
  66720e:	call   0x4e3452
  667213:	mov    QWORD PTR [rbp-0x78],rax
  667217:	cmp    QWORD PTR [rbp-0x78],0x0
  66721c:	je     0x667350
  667222:	mov    rax,QWORD PTR [rbp-0x238]
  667229:	mov    eax,DWORD PTR [rax+0x2]
  66722c:	mov    rdx,QWORD PTR [rbp-0x230]
  667233:	add    rdx,0x3a8
  66723a:	mov    esi,eax
  66723c:	mov    rdi,rdx
  66723f:	call   0x765e16
  667244:	mov    DWORD PTR [rbp-0x70],eax
  667247:	cmp    DWORD PTR [rbp-0x70],0x0
  66724b:	je     0x6680f8
  667251:	mov    eax,DWORD PTR [rbp-0x70]
  667254:	mov    rcx,QWORD PTR [rbp-0x230]
  66725b:	movsxd rdx,eax
  66725e:	mov    rax,rdx
  667261:	shl    rax,0x2
  667265:	add    rax,rdx
  667268:	shl    rax,0x2
  66726c:	lea    rax,[rcx+rax*1]
  667270:	add    rax,0x640
  667276:	mov    eax,DWORD PTR [rax+0x10]
  667279:	mov    DWORD PTR [rbp-0x6c],eax
  66727c:	mov    rax,QWORD PTR [rip+0x1827245]        # 0x1e8e4c8 ; reloc g_GlobalVariable @ 0x1f67ea0
  667283:	mov    rax,QWORD PTR [rax+0x12a9f8]
  66728a:	mov    edx,DWORD PTR [rbp-0x6c]
  66728d:	mov    esi,edx
  66728f:	mov    rdi,rax
  667292:	call   0x4f3e80
  667297:	mov    QWORD PTR [rbp-0x68],rax
  66729b:	cmp    QWORD PTR [rbp-0x68],0x0
  6672a0:	je     0x66733a
  6672a6:	mov    rax,QWORD PTR [rbp-0x68]
  6672aa:	mov    rdi,rax
  6672ad:	call   0x74cfbe
  6672b2:	mov    r12d,eax
  6672b5:	mov    rax,QWORD PTR [rbp-0x68]
  6672b9:	mov    rdi,rax
  6672bc:	call   0x74cf86
  6672c1:	mov    ebx,eax
  6672c3:	mov    rax,QWORD PTR [rbp-0x68]
  6672c7:	mov    rdi,rax
  6672ca:	call   0x74cf50
  6672cf:	mov    rdx,QWORD PTR [rbp-0x230]
  6672d6:	mov    ecx,DWORD PTR [rdx+0x9114c]
  6672dc:	mov    rdx,QWORD PTR [rbp-0x230]
  6672e3:	mov    edx,DWORD PTR [rdx+0x91148]
  6672e9:	mov    rsi,QWORD PTR [rbp-0x230]
  6672f0:	mov    DWORD PTR [rsp+0x20],r12d
  6672f5:	mov    DWORD PTR [rsp+0x18],ebx
  6672f9:	mov    DWORD PTR [rsp+0x10],eax
  6672fd:	mov    eax,DWORD PTR [rbp-0x6c]
  667300:	mov    DWORD PTR [rsp+0x8],eax
  667304:	mov    DWORD PTR [rsp],ecx
  667307:	lea    r9,[rip+0xd43cd3]        # 0x13aafe1 ; 'ddddd'
  66730e:	mov    r8d,0x1
  667314:	lea    rcx,[rip+0xd43ccc]        # 0x13aafe7 ; 'OnPutinCheck'
  66731b:	mov    rax,QWORD PTR [rip+0x18256c6]        # 0x1e8c9e8 ; reloc g_GlobalFunction @ 0x210aec0
  667322:	mov    rdi,rax
  667325:	mov    eax,0x0
  66732a:	call   0x4b223a
  66732f:	test   eax,eax
  667331:	je     0x66733a
  667333:	mov    eax,0x1
  667338:	jmp    0x66733f
  66733a:	mov    eax,0x0
  66733f:	test   al,al
  667341:	je     0x667350
  667343:	mov    rax,QWORD PTR [rbp-0x78]
  667347:	mov    eax,DWORD PTR [rax+0x1110]
  66734d:	mov    DWORD PTR [rbp-0x7c],eax
  667350:	mov    rax,QWORD PTR [rbp-0x238]
  667357:	mov    ecx,DWORD PTR [rax+0x2]
  66735a:	mov    edx,DWORD PTR [rbp-0x7c]
  66735d:	mov    rax,QWORD PTR [rbp-0x230]
  667364:	mov    eax,DWORD PTR [rax+0x2fc]
  66736a:	mov    r8d,ecx
  66736d:	mov    ecx,edx
  66736f:	mov    edx,0x11
  667374:	mov    esi,eax
  667376:	mov    rax,QWORD PTR [rip+0x182566b]        # 0x1e8c9e8 ; reloc g_GlobalFunction @ 0x210aec0
  66737d:	lea    rdi,[rax+0x2950]
  667384:	call   0x64f7de
  667389:	jmp    0x66812f
  66738e:	mov    rax,QWORD PTR [rbp-0x238]
  667395:	mov    eax,DWORD PTR [rax+0x2]
  667398:	test   eax,eax
  66739a:	jne    0x6673b6
  66739c:	mov    rax,QWORD PTR [rbp-0x230]
  6673a3:	add    rax,0x91130
  6673a9:	mov    rdi,rax
  6673ac:	call   0x4f475a
  6673b1:	jmp    0x66812f
  6673b6:	mov    rax,QWORD PTR [rbp-0x238]
  6673bd:	mov    eax,DWORD PTR [rax+0x2]
  6673c0:	cmp    eax,0x1
  6673c3:	jne    0x6680fb
  6673c9:	mov    rax,QWORD PTR [rbp-0x230]
  6673d0:	mov    rdi,rax
  6673d3:	call   0x4e3452
  6673d8:	mov    QWORD PTR [rbp-0x60],rax
  6673dc:	mov    DWORD PTR [rbp-0x54],0x0
  6673e3:	lea    rax,[rbp-0x250]
  6673ea:	mov    rdi,rax
  6673ed:	call   0x672b20
  6673f2:	cmp    QWORD PTR [rbp-0x60],0x0
  6673f7:	je     0x66764b
  6673fd:	mov    rax,QWORD PTR [rbp-0x230]
  667404:	add    rax,0x3a8
  66740a:	mov    rdi,rax
  66740d:	call   0x76d554
  667412:	mov    DWORD PTR [rbp-0x54],eax
  667415:	mov    eax,DWORD PTR [rbp-0x54]
  667418:	and    eax,0x2
  66741b:	test   eax,eax
  66741d:	je     0x667652
  667423:	mov    eax,DWORD PTR [rbp-0x54]
  667426:	and    eax,0x8
  667429:	test   eax,eax
  66742b:	je     0x667652
  667431:	mov    eax,DWORD PTR [rbp-0x54]
  667434:	and    eax,0x1
  667437:	test   al,al
  667439:	jne    0x667652
  66743f:	mov    rax,QWORD PTR [rbp-0x230]
  667446:	add    rax,0x91130
  66744c:	mov    rdi,rax
  66744f:	call   0x61b4a2
  667454:	mov    QWORD PTR [rbp-0x250],rax
  66745b:	jmp    0x6675bd
  667460:	lea    rax,[rbp-0x250]
  667467:	mov    rdi,rax
  66746a:	call   0x61b3c6
  66746f:	mov    eax,DWORD PTR [rax]
  667471:	mov    rdx,QWORD PTR [rbp-0x230]
  667478:	add    rdx,0x3a8
  66747f:	mov    esi,eax
  667481:	mov    rdi,rdx
  667484:	call   0x765e16
  667489:	mov    DWORD PTR [rbp-0x50],eax
  66748c:	cmp    DWORD PTR [rbp-0x50],0x0
  667490:	je     0x66764e
  667496:	mov    eax,DWORD PTR [rbp-0x50]
  667499:	mov    rcx,QWORD PTR [rbp-0x230]
  6674a0:	movsxd rdx,eax
  6674a3:	mov    rax,rdx
  6674a6:	shl    rax,0x2
  6674aa:	add    rax,rdx
  6674ad:	shl    rax,0x2
  6674b1:	lea    rax,[rcx+rax*1]
  6674b5:	add    rax,0x640
  6674bb:	mov    eax,DWORD PTR [rax+0x10]
  6674be:	mov    DWORD PTR [rbp-0x4c],eax
  6674c1:	mov    rax,QWORD PTR [rip+0x1827000]        # 0x1e8e4c8 ; reloc g_GlobalVariable @ 0x1f67ea0
  6674c8:	mov    rax,QWORD PTR [rax+0x12a9f8]
  6674cf:	mov    edx,DWORD PTR [rbp-0x4c]
  6674d2:	mov    esi,edx
  6674d4:	mov    rdi,rax
  6674d7:	call   0x4f3e80
  6674dc:	mov    QWORD PTR [rbp-0x48],rax
  6674e0:	cmp    QWORD PTR [rbp-0x48],0x0
  6674e5:	je     0x66758d
  6674eb:	mov    rax,QWORD PTR [rbp-0x48]
  6674ef:	mov    rdi,rax
  6674f2:	call   0x74cfbe
  6674f7:	mov    r12d,eax
  6674fa:	mov    rax,QWORD PTR [rbp-0x48]
  6674fe:	mov    rdi,rax
  667501:	call   0x74cf86
  667506:	mov    ebx,eax
  667508:	mov    rax,QWORD PTR [rbp-0x48]
  66750c:	mov    rdi,rax
  66750f:	call   0x74cf50
  667514:	mov    rdx,QWORD PTR [rbp-0x230]
  66751b:	mov    ecx,DWORD PTR [rdx+0x9114c]
  667521:	mov    rdx,QWORD PTR [rbp-0x230]
  667528:	mov    edx,DWORD PTR [rdx+0x91148]
  66752e:	mov    rsi,QWORD PTR [rbp-0x230]
  667535:	mov    DWORD PTR [rsp+0x20],r12d
  66753a:	mov    DWORD PTR [rsp+0x18],ebx
  66753e:	mov    DWORD PTR [rsp+0x10],eax
  667542:	mov    eax,DWORD PTR [rbp-0x4c]
  667545:	mov    DWORD PTR [rsp+0x8],eax
  667549:	mov    DWORD PTR [rsp],ecx
  66754c:	lea    r9,[rip+0xd43a8e]        # 0x13aafe1 ; 'ddddd'
  667553:	mov    r8d,0x1
  667559:	lea    rcx,[rip+0xd43a87]        # 0x13aafe7 ; 'OnPutinCheck'
  667560:	mov    rax,QWORD PTR [rip+0x1825481]        # 0x1e8c9e8 ; reloc g_GlobalFunction @ 0x210aec0
  667567:	mov    rdi,rax
  66756a:	mov    eax,0x0
  66756f:	call   0x4b223a
  667574:	test   eax,eax
  667576:	je     0x66758d
  667578:	mov    rax,QWORD PTR [rbp-0x60]
  66757c:	mov    eax,DWORD PTR [rax+0x1110]
  667582:	test   eax,eax
  667584:	jne    0x66758d
  667586:	mov    eax,0x1
  66758b:	jmp    0x667592
  66758d:	mov    eax,0x0
  667592:	test   al,al
  667594:	jne    0x667651
  66759a:	lea    rax,[rbp-0x250]
  6675a1:	mov    rdi,rax
  6675a4:	call   0x61b3c6
  6675a9:	mov    edx,DWORD PTR [rbp-0x4c]
  6675ac:	mov    DWORD PTR [rax],edx
  6675ae:	lea    rax,[rbp-0x250]
  6675b5:	mov    rdi,rax
  6675b8:	call   0x672b72
  6675bd:	mov    rax,QWORD PTR [rbp-0x230]
  6675c4:	add    rax,0x91130
  6675ca:	mov    rdi,rax
  6675cd:	call   0x618fa2
  6675d2:	mov    QWORD PTR [rbp-0x240],rax
  6675d9:	lea    rdx,[rbp-0x240]
  6675e0:	lea    rax,[rbp-0x250]
  6675e7:	mov    rsi,rdx
  6675ea:	mov    rdi,rax
  6675ed:	call   0x672b35
  6675f2:	test   al,al
  6675f4:	jne    0x667460
  6675fa:	mov    rax,QWORD PTR [rbp-0x230]
  667601:	mov    ecx,DWORD PTR [rax+0x9114c]
  667607:	mov    rax,QWORD PTR [rbp-0x230]
  66760e:	mov    edx,DWORD PTR [rax+0x91148]
  667614:	mov    rax,QWORD PTR [rbp-0x230]
  66761b:	mov    DWORD PTR [rsp],ecx
  66761e:	lea    r9,[rip+0xd432be]        # 0x13aa8e3 ; 'd'
  667625:	mov    r8d,0x1
  66762b:	lea    rcx,[rip+0xd439c2]        # 0x13aaff4 ; 'OnPutinComplete'
  667632:	mov    rsi,rax
  667635:	mov    rax,QWORD PTR [rip+0x18253ac]        # 0x1e8c9e8 ; reloc g_GlobalFunction @ 0x210aec0
  66763c:	mov    rdi,rax
  66763f:	mov    eax,0x0
  667644:	call   0x4b223a
  667649:	jmp    0x667652
  66764b:	nop
  66764c:	jmp    0x667652
  66764e:	nop
  66764f:	jmp    0x667652
  667651:	nop
  667652:	mov    rax,QWORD PTR [rbp-0x230]
  667659:	add    rax,0x91130
  66765f:	mov    rdi,rax
  667662:	call   0x4f475a
  667667:	mov    rax,QWORD PTR [rbp-0x230]
  66766e:	mov    DWORD PTR [rax+0x91148],0x0
  667678:	mov    rax,QWORD PTR [rbp-0x230]
  66767f:	mov    DWORD PTR [rax+0x9114c],0x0
  667689:	jmp    0x66812f
  66768e:	mov    rax,QWORD PTR [rbp-0x230]
  667695:	add    rax,0x91130
  66769b:	mov    rdi,rax
  66769e:	call   0x4f6d7e
  6676a3:	cmp    rax,0x1d
  6676a7:	seta   al
  6676aa:	test   al,al
  6676ac:	jne    0x6680fe
  6676b2:	mov    rax,QWORD PTR [rbp-0x238]
  6676b9:	lea    rdx,[rax+0x2]
  6676bd:	mov    rax,QWORD PTR [rbp-0x230]
  6676c4:	add    rax,0x91130
  6676ca:	mov    rsi,rdx
  6676cd:	mov    rdi,rax
  6676d0:	call   0x617670
  6676d5:	jmp    0x66812f
  6676da:	mov    rax,QWORD PTR [rbp-0x238]
  6676e1:	mov    edx,DWORD PTR [rax+0x2]
  6676e4:	mov    rax,QWORD PTR [rbp-0x230]
  6676eb:	mov    rsi,rax
  6676ee:	mov    rax,QWORD PTR [rip+0x1826dd3]        # 0x1e8e4c8 ; reloc g_GlobalVariable @ 0x1f67ea0
  6676f5:	lea    rdi,[rax+0x12e8c8]
  6676fc:	call   0xafb3fa
  667701:	jmp    0x66812f
  667706:	mov    rax,QWORD PTR [rbp-0x238]
  66770d:	mov    eax,DWORD PTR [rax+0x2]
  667710:	mov    rdx,QWORD PTR [rbp-0x230]
  667717:	add    rdx,0x90e88
  66771e:	mov    esi,eax
  667720:	mov    rdi,rdx
  667723:	call   0x4ea410
  667728:	jmp    0x66812f
  66772d:	mov    rax,QWORD PTR [rbp-0x238]
  667734:	mov    eax,DWORD PTR [rax+0x2]
  667737:	mov    rdx,QWORD PTR [rbp-0x230]
  66773e:	add    rdx,0x90e88
  667745:	mov    esi,eax
  667747:	mov    rdi,rdx
  66774a:	call   0x4ea58c
  66774f:	jmp    0x66812f
  667754:	mov    rax,QWORD PTR [rbp-0x230]
  66775b:	mov    edx,0x0
  667760:	mov    rsi,rax
  667763:	mov    rax,QWORD PTR [rip+0x1823d06]        # 0x1e8b470 ; reloc g_kTmzTongData @ 0x39ee7e0
  66776a:	mov    rdi,rax
  66776d:	call   0xb628d0
  667772:	jmp    0x66812f
  667777:	mov    rax,QWORD PTR [rbp-0x230]
  66777e:	mov    edx,0x0
  667783:	mov    rsi,rax
  667786:	mov    rax,QWORD PTR [rip+0x182259b]        # 0x1e89d28 ; reloc g_kTmzTongRankData @ 0x3a0f060
  66778d:	mov    rdi,rax
  667790:	call   0xb6a2e0
  667795:	jmp    0x66812f
  66779a:	mov    rax,QWORD PTR [rbp-0x238]
  6677a1:	mov    eax,DWORD PTR [rax+0x2]
  6677a4:	mov    rdx,QWORD PTR [rbp-0x230]
  6677ab:	add    rdx,0x91158
  6677b2:	mov    esi,eax
  6677b4:	mov    rdi,rdx
  6677b7:	call   0xb8cf70
  6677bc:	jmp    0x66812f
  6677c1:	mov    rax,QWORD PTR [rbp-0x238]
  6677c8:	mov    eax,DWORD PTR [rax+0x2]
  6677cb:	mov    rdx,QWORD PTR [rbp-0x230]
  6677d2:	add    rdx,0x91158
  6677d9:	mov    esi,eax
  6677db:	mov    rdi,rdx
  6677de:	call   0xb8d486
  6677e3:	jmp    0x66812f
  6677e8:	mov    rax,QWORD PTR [rbp-0x238]
  6677ef:	mov    eax,DWORD PTR [rax+0x2]
  6677f2:	mov    rdx,QWORD PTR [rbp-0x230]
  6677f9:	add    rdx,0x91158
  667800:	mov    esi,eax
  667802:	mov    rdi,rdx
  667805:	call   0xb8df1c
  66780a:	jmp    0x66812f
  66780f:	mov    rax,QWORD PTR [rbp-0x238]
  667816:	mov    eax,DWORD PTR [rax+0x2]
  667819:	mov    rdx,QWORD PTR [rbp-0x230]
  667820:	add    rdx,0x91158
  667827:	mov    esi,eax
  667829:	mov    rdi,rdx
  66782c:	call   0xb8e198
  667831:	jmp    0x66812f
  667836:	mov    rax,QWORD PTR [rbp-0x238]
  66783d:	mov    eax,DWORD PTR [rax+0x2]
  667840:	mov    rdx,QWORD PTR [rbp-0x230]
  667847:	add    rdx,0x91158
  66784e:	mov    esi,eax
  667850:	mov    rdi,rdx
  667853:	call   0xb8e228
  667858:	jmp    0x66812f
  66785d:	mov    rax,QWORD PTR [rbp-0x230]
  667864:	add    rax,0x91158
  66786a:	mov    rdi,rax
  66786d:	call   0xb8b97e
  667872:	jmp    0x66812f
  667877:	mov    rax,QWORD PTR [rbp-0x238]
  66787e:	mov    eax,DWORD PTR [rax+0x2]
  667881:	mov    rdx,QWORD PTR [rbp-0x230]
  667888:	lea    rcx,[rdx+0x91168]
  66788f:	mov    edx,0x0
  667894:	mov    esi,eax
  667896:	mov    rdi,rcx
  667899:	call   0xb97348
  66789e:	jmp    0x66812f
  6678a3:	mov    rax,QWORD PTR [rbp-0x238]
  6678aa:	mov    eax,DWORD PTR [rax+0x2]
  6678ad:	mov    rdx,QWORD PTR [rbp-0x230]
  6678b4:	add    rdx,0x91168
  6678bb:	mov    esi,eax
  6678bd:	mov    rdi,rdx
  6678c0:	call   0xb98da2
  6678c5:	jmp    0x66812f
  6678ca:	mov    rax,QWORD PTR [rbp-0x230]
  6678d1:	add    rax,0x91168
  6678d7:	mov    rdi,rax
  6678da:	call   0xb9919e
  6678df:	jmp    0x66812f
  6678e4:	mov    rax,QWORD PTR [rbp-0x238]
  6678eb:	mov    eax,DWORD PTR [rax+0x2]
  6678ee:	mov    ebx,eax
  6678f0:	call   0xbb209c
  6678f5:	mov    rcx,QWORD PTR [rbp-0x230]
  6678fc:	mov    edx,ebx
  6678fe:	mov    rsi,rcx
  667901:	mov    rdi,rax
  667904:	call   0xbb26e6
  667909:	jmp    0x66812f
  66790e:	mov    rax,QWORD PTR [rbp-0x238]
  667915:	mov    ebx,DWORD PTR [rax+0x2]
  667918:	call   0xbb209c
  66791d:	mov    esi,ebx
  66791f:	mov    rdi,rax
  667922:	call   0xbb2684
  667927:	mov    QWORD PTR [rbp-0x40],rax
  66792b:	cmp    QWORD PTR [rbp-0x40],0x0
  667930:	je     0x66795d
  667932:	mov    rax,QWORD PTR [rbp-0x40]
  667936:	mov    rax,QWORD PTR [rax]
  667939:	add    rax,0x20
  66793d:	mov    rax,QWORD PTR [rax]
  667940:	mov    rbx,QWORD PTR [rbp-0x230]
  667947:	mov    rcx,QWORD PTR [rbp-0x40]
  66794b:	mov    edx,0x0
  667950:	mov    rsi,rbx
  667953:	mov    rdi,rcx
  667956:	call   rax
  667958:	jmp    0x66812f
  66795d:	mov    rax,QWORD PTR [rbp-0x238]
  667964:	mov    eax,DWORD PTR [rax+0x2]
  667967:	mov    edx,eax
  667969:	lea    rsi,[rip+0xd42f88]        # 0x13aa8f8 ; 'Error common enhance type %d'
  667970:	mov    edi,0x3
  667975:	mov    eax,0x0
  66797a:	call   0xf6029c
  66797f:	jmp    0x66812f
  667984:	mov    rax,QWORD PTR [rbp-0x238]
  66798b:	mov    edx,DWORD PTR [rax+0x2]
  66798e:	mov    eax,DWORD PTR [rbp-0x85c]
  667994:	mov    esi,eax
  667996:	mov    rax,QWORD PTR [rip+0x1826b2b]        # 0x1e8e4c8 ; reloc g_GlobalVariable @ 0x1f67ea0
  66799d:	lea    rdi,[rax+0x12e9a8]
  6679a4:	call   0xbc6892
  6679a9:	jmp    0x66812f
  6679ae:	mov    rax,QWORD PTR [rbp-0x238]
  6679b5:	mov    eax,DWORD PTR [rax+0x2]
  6679b8:	test   eax,eax
  6679ba:	je     0x6679c3
  6679bc:	mov    eax,0x1
  6679c1:	jmp    0x6679c8
  6679c3:	mov    eax,0x0
  6679c8:	mov    rdx,QWORD PTR [rbp-0x230]
  6679cf:	mov    esi,eax
  6679d1:	mov    rdi,rdx
  6679d4:	call   0x4e7c9c
  6679d9:	jmp    0x66812f
  6679de:	mov    rax,QWORD PTR [rbp-0x238]
  6679e5:	mov    eax,DWORD PTR [rax+0x2]
  6679e8:	mov    ebx,eax
  6679ea:	call   0xc77730
  6679ef:	mov    rcx,QWORD PTR [rbp-0x230]
  6679f6:	mov    edx,ebx
  6679f8:	mov    rsi,rcx
  6679fb:	mov    rdi,rax
  6679fe:	call   0xc77f36
  667a03:	jmp    0x66812f
  667a08:	mov    rax,QWORD PTR [rbp-0x238]
  667a0f:	mov    eax,DWORD PTR [rax+0x2]
  667a12:	mov    ebx,eax
  667a14:	call   0xc77730
  667a19:	mov    rcx,QWORD PTR [rbp-0x230]
  667a20:	mov    edx,ebx
  667a22:	mov    rsi,rcx
  667a25:	mov    rdi,rax
  667a28:	call   0xc7818a
  667a2d:	jmp    0x66812f
  667a32:	mov    rax,QWORD PTR [rbp-0x238]
  667a39:	mov    eax,DWORD PTR [rax+0x2]
  667a3c:	mov    ebx,eax
  667a3e:	call   0xc77730
  667a43:	mov    rcx,QWORD PTR [rbp-0x230]
  667a4a:	mov    edx,ebx
  667a4c:	mov    rsi,rcx
  667a4f:	mov    rdi,rax
  667a52:	call   0xc78732
  667a57:	jmp    0x66812f
  667a5c:	mov    rax,QWORD PTR [rbp-0x238]
  667a63:	mov    eax,DWORD PTR [rax+0x2]
  667a66:	mov    ebx,eax
  667a68:	call   0xcf19bc
  667a6d:	mov    esi,ebx
  667a6f:	mov    rdi,rax
  667a72:	call   0xcf1e84
  667a77:	mov    QWORD PTR [rbp-0x38],rax
  667a7b:	cmp    QWORD PTR [rbp-0x38],0x0
  667a80:	je     0x668101
  667a86:	mov    rcx,QWORD PTR [rbp-0x230]
  667a8d:	mov    rax,QWORD PTR [rbp-0x38]
  667a91:	mov    edx,0x0
  667a96:	mov    rsi,rcx
  667a99:	mov    rdi,rax
  667a9c:	call   0xceb40a
  667aa1:	jmp    0x66812f
  667aa6:	mov    rax,QWORD PTR [rbp-0x230]
  667aad:	add    rax,0x5f28
  667ab3:	mov    rdi,rax
  667ab6:	call   0x53b546
  667abb:	mov    QWORD PTR [rbp-0x30],rax
  667abf:	cmp    QWORD PTR [rbp-0x30],0x0
  667ac4:	je     0x668104
  667aca:	mov    rdx,QWORD PTR [rbp-0x230]
  667ad1:	mov    rax,QWORD PTR [rbp-0x30]
  667ad5:	mov    rsi,rdx
  667ad8:	mov    rdi,rax
  667adb:	call   0x54e708
  667ae0:	jmp    0x66812f
  667ae5:	mov    rax,QWORD PTR [rbp-0x238]
  667aec:	mov    eax,DWORD PTR [rax+0x2]
  667aef:	test   eax,eax
  667af1:	jne    0x668107
  667af7:	mov    rax,QWORD PTR [rbp-0x230]
  667afe:	add    rax,0x92a50
  667b04:	mov    rdi,rax
  667b07:	call   0xd0c160
  667b0c:	jmp    0x66812f
  667b11:	mov    rax,QWORD PTR [rbp-0x238]
  667b18:	mov    eax,DWORD PTR [rax+0x2]
  667b1b:	test   eax,eax
  667b1d:	jne    0x66810a
  667b23:	mov    rax,QWORD PTR [rbp-0x230]
  667b2a:	add    rax,0x92a50
  667b30:	mov    rdi,rax
  667b33:	call   0xd0c186
  667b38:	jmp    0x66812f
  667b3d:	mov    rax,QWORD PTR [rbp-0x238]
  667b44:	mov    eax,DWORD PTR [rax+0x2]
  667b47:	test   eax,eax
  667b49:	jne    0x66810d
  667b4f:	mov    rax,QWORD PTR [rbp-0x230]
  667b56:	add    rax,0x92a50
  667b5c:	mov    rdi,rax
  667b5f:	call   0xd0c136
  667b64:	jmp    0x66812f
  667b69:	mov    rax,QWORD PTR [rbp-0x238]
  667b70:	mov    eax,DWORD PTR [rax+0x2]
  667b73:	test   eax,eax
  667b75:	jne    0x668110
  667b7b:	mov    rax,QWORD PTR [rbp-0x230]
  667b82:	add    rax,0x92a50
  667b88:	mov    rdi,rax
  667b8b:	call   0xd0c228
  667b90:	jmp    0x66812f
  667b95:	mov    rax,QWORD PTR [rbp-0x238]
  667b9c:	mov    eax,DWORD PTR [rax+0x2]
  667b9f:	test   eax,eax
  667ba1:	jne    0x668113
  667ba7:	mov    rax,QWORD PTR [rbp-0x230]
  667bae:	add    rax,0x92a50
  667bb4:	mov    rdi,rax
  667bb7:	call   0xd0c404
  667bbc:	jmp    0x66812f
  667bc1:	mov    rax,QWORD PTR [rbp-0x238]
  667bc8:	mov    eax,DWORD PTR [rax+0x2]
  667bcb:	test   eax,eax
  667bcd:	jne    0x668116
  667bd3:	mov    rax,QWORD PTR [rbp-0x230]
  667bda:	add    rax,0x92a50
  667be0:	mov    rdi,rax
  667be3:	call   0xd0cb4a
  667be8:	jmp    0x66812f
  667bed:	mov    rax,QWORD PTR [rbp-0x238]
  667bf4:	mov    eax,DWORD PTR [rax+0x2]
  667bf7:	test   eax,eax
  667bf9:	jne    0x668119
  667bff:	mov    rax,QWORD PTR [rbp-0x230]
  667c06:	add    rax,0x92a50
  667c0c:	mov    rdi,rax
  667c0f:	call   0xd0c61a
  667c14:	jmp    0x66812f
  667c19:	mov    rax,QWORD PTR [rbp-0x238]
  667c20:	mov    eax,DWORD PTR [rax+0x2]
  667c23:	test   eax,eax
  667c25:	jne    0x66811c
  667c2b:	mov    rax,QWORD PTR [rbp-0x230]
  667c32:	add    rax,0x92a50
  667c38:	mov    rdi,rax
  667c3b:	call   0xd0c78a
  667c40:	jmp    0x66812f
  667c45:	mov    rax,QWORD PTR [rbp-0x238]
  667c4c:	mov    eax,DWORD PTR [rax+0x2]
  667c4f:	test   eax,eax
  667c51:	jne    0x66811f
  667c57:	mov    rax,QWORD PTR [rbp-0x230]
  667c5e:	add    rax,0x92a50
  667c64:	mov    rdi,rax
  667c67:	call   0xd0c86c
  667c6c:	jmp    0x66812f
  667c71:	mov    rax,QWORD PTR [rbp-0x238]
  667c78:	mov    eax,DWORD PTR [rax+0x2]
  667c7b:	test   eax,eax
  667c7d:	jne    0x668122
  667c83:	mov    rax,QWORD PTR [rbp-0x230]
  667c8a:	add    rax,0x92a50
  667c90:	mov    rdi,rax
  667c93:	call   0xd0c8c0
  667c98:	jmp    0x66812f
  667c9d:	mov    rax,QWORD PTR [rbp-0x238]
  667ca4:	mov    eax,DWORD PTR [rax+0x2]
  667ca7:	test   eax,eax
  667ca9:	jne    0x668125
  667caf:	mov    rax,QWORD PTR [rbp-0x230]
  667cb6:	add    rax,0x92a50
  667cbc:	mov    rdi,rax
  667cbf:	call   0xd0c914
  667cc4:	jmp    0x66812f
  667cc9:	mov    rax,QWORD PTR [rbp-0x238]
  667cd0:	mov    eax,DWORD PTR [rax+0x2]
  667cd3:	test   eax,eax
  667cd5:	jne    0x668128
  667cdb:	mov    rax,QWORD PTR [rbp-0x230]
  667ce2:	add    rax,0x92a50
  667ce8:	mov    rdi,rax
  667ceb:	call   0xd0c95a
  667cf0:	jmp    0x66812f
  667cf5:	mov    rax,QWORD PTR [rbp-0x230]
  667cfc:	add    rax,0x92aa8
  667d02:	mov    rdi,rax
  667d05:	call   0xd1b470
  667d0a:	jmp    0x66812f
  667d0f:	mov    rax,QWORD PTR [rbp-0x230]
  667d16:	add    rax,0x92c70
  667d1c:	mov    rdi,rax
  667d1f:	call   0xd22626
  667d24:	jmp    0x66812f
  667d29:	mov    rax,QWORD PTR [rbp-0x238]
  667d30:	movzx  eax,WORD PTR [rax+0x4]
  667d34:	movzx  edx,ax
  667d37:	mov    rax,QWORD PTR [rbp-0x238]
  667d3e:	movzx  eax,WORD PTR [rax+0x2]
  667d42:	movzx  eax,ax
  667d45:	mov    rcx,QWORD PTR [rbp-0x230]
  667d4c:	add    rcx,0x92aa8
  667d53:	mov    esi,eax
  667d55:	mov    rdi,rcx
  667d58:	call   0xd1b52a
  667d5d:	jmp    0x66812f
  667d62:	mov    rax,QWORD PTR [rbp-0x238]
  667d69:	movzx  eax,WORD PTR [rax+0x4]
  667d6d:	movzx  edx,ax
  667d70:	mov    rax,QWORD PTR [rbp-0x238]
  667d77:	movzx  eax,WORD PTR [rax+0x2]
  667d7b:	movzx  eax,ax
  667d7e:	mov    rcx,QWORD PTR [rbp-0x230]
  667d85:	add    rcx,0x92c70
  667d8c:	mov    esi,eax
  667d8e:	mov    rdi,rcx
  667d91:	call   0xd226e0
  667d96:	jmp    0x66812f
  667d9b:	mov    rax,QWORD PTR [rbp-0x238]
  667da2:	mov    eax,DWORD PTR [rax+0x2]
  667da5:	mov    rdx,QWORD PTR [rbp-0x230]
  667dac:	add    rdx,0x92e38
  667db3:	mov    esi,eax
  667db5:	mov    rdi,rdx
  667db8:	call   0xd30420
  667dbd:	jmp    0x66812f
  667dc2:	mov    rax,QWORD PTR [rbp-0x238]
  667dc9:	movzx  eax,WORD PTR [rax+0x4]
  667dcd:	movzx  r13d,ax
  667dd1:	mov    rax,QWORD PTR [rbp-0x238]
  667dd8:	movzx  eax,WORD PTR [rax+0x2]
  667ddc:	movzx  r12d,ax
  667de0:	call   0xbabc2c
  667de5:	mov    rbx,QWORD PTR [rbp-0x230]
  667dec:	mov    ecx,r13d
  667def:	mov    edx,r12d
  667df2:	mov    rsi,rbx
  667df5:	mov    rdi,rax
  667df8:	call   0xbabf22
  667dfd:	jmp    0x66812f
  667e02:	mov    rax,QWORD PTR [rbp-0x238]
  667e09:	mov    ebx,DWORD PTR [rax+0x2]
  667e0c:	lea    rdi,[rip+0xd431f5]        # 0x13ab008 ; '\\script\\global\\count_down_revive.lua'
  667e13:	call   0xf5680b
  667e18:	mov    edx,eax
  667e1a:	mov    rax,QWORD PTR [rbp-0x230]
  667e21:	mov    DWORD PTR [rsp],ebx
  667e24:	lea    r9,[rip+0xd42ab8]        # 0x13aa8e3 ; 'd'
  667e2b:	mov    r8d,0x1
  667e31:	lea    rcx,[rip+0xd431f5]        # 0x13ab02d ; 'OnRevive'
  667e38:	mov    rsi,rax
  667e3b:	mov    rax,QWORD PTR [rip+0x1824ba6]        # 0x1e8c9e8 ; reloc g_GlobalFunction @ 0x210aec0
  667e42:	mov    rdi,rax
  667e45:	mov    eax,0x0
  667e4a:	call   0x4b223a
  667e4f:	jmp    0x66812f
  667e54:	mov    rax,QWORD PTR [rbp-0x238]
  667e5b:	mov    eax,DWORD PTR [rax+0x2]
  667e5e:	mov    rdx,QWORD PTR [rbp-0x230]
  667e65:	add    rdx,0x91158
  667e6c:	mov    esi,eax
  667e6e:	mov    rdi,rdx
  667e71:	call   0xb8fbbc
  667e76:	jmp    0x66812f
  667e7b:	mov    rax,QWORD PTR [rbp-0x238]
  667e82:	mov    eax,DWORD PTR [rax+0x2]
  667e85:	mov    ebx,eax
  667e87:	call   0x4ba494
  667e8c:	mov    esi,ebx
  667e8e:	mov    rdi,rax
  667e91:	call   0xda654a
  667e96:	mov    QWORD PTR [rbp-0x28],rax
  667e9a:	cmp    QWORD PTR [rbp-0x28],0x0
  667e9f:	je     0x66812b
  667ea5:	mov    rdx,QWORD PTR [rbp-0x230]
  667eac:	mov    rax,QWORD PTR [rbp-0x28]
  667eb0:	mov    rsi,rdx
  667eb3:	mov    rdi,rax
  667eb6:	call   0xdac878
  667ebb:	jmp    0x66812f
  667ec0:	mov    rax,QWORD PTR [rbp-0x230]
  667ec7:	mov    rax,QWORD PTR [rax+0x180]
  667ece:	test   rax,rax
  667ed1:	je     0x66812e
  667ed7:	mov    rax,QWORD PTR [rbp-0x230]
  667ede:	lea    rdx,[rax+0x910b8]
  667ee5:	mov    rax,QWORD PTR [rbp-0x230]
  667eec:	mov    rsi,rax
  667eef:	mov    rdi,rdx
  667ef2:	call   0x79dc0a
  667ef7:	jmp    0x66812f
  667efc:	mov    rax,QWORD PTR [rbp-0x230]
  667f03:	mov    edx,0x3
  667f08:	lea    rsi,[rip+0xd43127]        # 0x13ab036 ; 'r_.._2021-03-28_22:28:20'
  667f0f:	mov    rdi,rax
  667f12:	call   0x4e7a20
  667f17:	jmp    0x66812f
  667f1c:	lea    rdi,[rip+0xd429f5]        # 0x13aa918 ; '\\script\\function\\invite_code\\ic_head.lua'
  667f23:	call   0xf5680b
  667f28:	mov    edx,eax
  667f2a:	mov    rax,QWORD PTR [rbp-0x230]
  667f31:	mov    r9d,0x0
  667f37:	mov    r8d,0x0
  667f3d:	lea    rcx,[rip+0xd4310b]        # 0x13ab04f ; 'RequestInviteData'
  667f44:	mov    rsi,rax
  667f47:	mov    rax,QWORD PTR [rip+0x1824a9a]        # 0x1e8c9e8 ; reloc g_GlobalFunction @ 0x210aec0
  667f4e:	mov    rdi,rax
  667f51:	call   0x4b1dae
  667f56:	jmp    0x66812f
  667f5b:	mov    rax,QWORD PTR [rbp-0x238]
  667f62:	mov    eax,DWORD PTR [rax+0x2]
  667f65:	mov    ebx,eax
  667f67:	lea    rdi,[rip+0xd430fa]        # 0x13ab068 ; '\\script\\function\\cdkey\\ck_head.lua'
  667f6e:	call   0xf5680b
  667f73:	mov    edx,eax
  667f75:	mov    rax,QWORD PTR [rbp-0x230]
  667f7c:	mov    DWORD PTR [rsp],ebx
  667f7f:	lea    r9,[rip+0xd4295d]        # 0x13aa8e3 ; 'd'
  667f86:	mov    r8d,0x0
  667f8c:	lea    rcx,[rip+0xd430f8]        # 0x13ab08b ; 'ActiveTitle'
  667f93:	mov    rsi,rax
  667f96:	mov    rax,QWORD PTR [rip+0x1824a4b]        # 0x1e8c9e8 ; reloc g_GlobalFunction @ 0x210aec0
  667f9d:	mov    rdi,rax
  667fa0:	mov    eax,0x0
  667fa5:	call   0x4b223a
  667faa:	jmp    0x66812f
  667faf:	mov    rax,QWORD PTR [rbp-0x238]
  667fb6:	mov    ecx,DWORD PTR [rax+0x2]
  667fb9:	mov    rax,QWORD PTR [rbp-0x238]
  667fc0:	movzx  eax,BYTE PTR [rax+0x1]
  667fc4:	movzx  edx,al
  667fc7:	mov    rax,QWORD PTR [rbp-0x230]
  667fce:	add    rax,0x380
  667fd4:	mov    r9d,ecx
  667fd7:	mov    r8d,edx
  667fda:	mov    rcx,rax
  667fdd:	lea    rdx,[rip+0xd44f8c]        # 0x13acf70 ; 'C2S_Notify'
  667fe4:	lea    rsi,[rip+0xd430ad]        # 0x13ab098 ; '[net cheat]%s acc=%s invalid type %d %u'
  667feb:	mov    edi,0x1000003
  667ff0:	mov    eax,0x0
  667ff5:	call   0xf6029c
  667ffa:	jmp    0x66812f
  667fff:	nop
  668000:	jmp    0x66812f
  668005:	nop
  668006:	jmp    0x66812f
  66800b:	nop
  66800c:	jmp    0x66812f
  668011:	nop
  668012:	jmp    0x66812f
  668017:	nop
  668018:	jmp    0x66812f
  66801d:	nop
  66801e:	jmp    0x66812f
  668023:	nop
  668024:	jmp    0x66812f
  668029:	nop
  66802a:	jmp    0x66812f
  66802f:	nop
  668030:	jmp    0x66812f
  668035:	nop
  668036:	jmp    0x66812f
  66803b:	nop
  66803c:	jmp    0x66812f
  668041:	nop
  668042:	jmp    0x66812f
  668047:	nop
  668048:	jmp    0x66812f
  66804d:	nop
  66804e:	jmp    0x66812f
  668053:	nop
  668054:	jmp    0x66812f
  668059:	nop
  66805a:	jmp    0x66812f
  66805f:	nop
  668060:	jmp    0x66812f
  668065:	nop
  668066:	jmp    0x66812f
  66806b:	nop
  66806c:	jmp    0x66812f
  668071:	nop
  668072:	jmp    0x66812f
  668077:	nop
  668078:	jmp    0x66812f
  66807d:	nop
  66807e:	jmp    0x66812f
  668083:	nop
  668084:	jmp    0x66812f
  668089:	nop
  66808a:	jmp    0x66812f
  66808f:	nop
  668090:	jmp    0x66812f
  668095:	nop
  668096:	jmp    0x66812f
  66809b:	nop
  66809c:	jmp    0x66812f
  6680a1:	nop
  6680a2:	jmp    0x66812f
  6680a7:	nop
  6680a8:	jmp    0x66812f
  6680ad:	nop
  6680ae:	jmp    0x66812f
  6680b0:	nop
  6680b1:	jmp    0x66812f
  6680b3:	nop
  6680b4:	jmp    0x66812f
  6680b6:	nop
  6680b7:	jmp    0x66812f
  6680b9:	nop
  6680ba:	jmp    0x66812f
  6680bc:	nop
  6680bd:	jmp    0x66812f
  6680bf:	nop
  6680c0:	jmp    0x66812f
  6680c2:	nop
  6680c3:	jmp    0x66812f
  6680c5:	nop
  6680c6:	jmp    0x66812f
  6680c8:	nop
  6680c9:	jmp    0x66812f
  6680cb:	nop
  6680cc:	jmp    0x66812f
  6680ce:	nop
  6680cf:	jmp    0x66812f
  6680d1:	nop
  6680d2:	jmp    0x66812f
  6680d4:	nop
  6680d5:	jmp    0x66812f
  6680d7:	nop
  6680d8:	jmp    0x66812f
  6680da:	nop
  6680db:	jmp    0x66812f
  6680dd:	nop
  6680de:	jmp    0x66812f
  6680e0:	nop
  6680e1:	jmp    0x66812f
  6680e3:	nop
  6680e4:	jmp    0x66812f
  6680e6:	nop
  6680e7:	jmp    0x66812f
  6680e9:	nop
  6680ea:	jmp    0x66812f
  6680ec:	nop
  6680ed:	jmp    0x66812f
  6680ef:	nop
  6680f0:	jmp    0x66812f
  6680f2:	nop
  6680f3:	jmp    0x66812f
  6680f5:	nop
  6680f6:	jmp    0x66812f
  6680f8:	nop
  6680f9:	jmp    0x66812f
  6680fb:	nop
  6680fc:	jmp    0x66812f
  6680fe:	nop
  6680ff:	jmp    0x66812f
  668101:	nop
  668102:	jmp    0x66812f
  668104:	nop
  668105:	jmp    0x66812f
  668107:	nop
  668108:	jmp    0x66812f
  66810a:	nop
  66810b:	jmp    0x66812f
  66810d:	nop
  66810e:	jmp    0x66812f
  668110:	nop
  668111:	jmp    0x66812f
  668113:	nop
  668114:	jmp    0x66812f
  668116:	nop
  668117:	jmp    0x66812f
  668119:	nop
  66811a:	jmp    0x66812f
  66811c:	nop
  66811d:	jmp    0x66812f
  66811f:	nop
  668120:	jmp    0x66812f
  668122:	nop
  668123:	jmp    0x66812f
  668125:	nop
  668126:	jmp    0x66812f
  668128:	nop
  668129:	jmp    0x66812f
  66812b:	nop
  66812c:	jmp    0x66812f
  66812e:	nop
  66812f:	add    rsp,0x880
  668136:	pop    rbx
  668137:	pop    r12
  668139:	pop    r13
  66813b:	pop    r14
  66813d:	leave
  66813e:	ret
  66813f:	nop


# ARCHIVE ENTRY: gs-architecture-static-20261003/evidence/network-func-668140.asm
; EH range 0x668140..0x6681d8, symbol KProtocolProcess::C2S_PlayerBuyCmd(int, unsigned char*, int)
  668140:	push   rbp
  668141:	mov    rbp,rsp
  668144:	push   rbx
  668145:	sub    rsp,0x48
  668149:	mov    QWORD PTR [rbp-0x28],rdi
  66814d:	mov    DWORD PTR [rbp-0x2c],esi
  668150:	mov    QWORD PTR [rbp-0x38],rdx
  668154:	mov    DWORD PTR [rbp-0x3c],ecx
  668157:	mov    rax,QWORD PTR [rbp-0x38]
  66815b:	mov    QWORD PTR [rbp-0x20],rax
  66815f:	mov    rax,QWORD PTR [rip+0x1826362]        # 0x1e8e4c8 ; reloc g_GlobalVariable @ 0x1f67ea0
  668166:	mov    rax,QWORD PTR [rax+0x12a9e0]
  66816d:	mov    edx,DWORD PTR [rbp-0x2c]
  668170:	mov    esi,edx
  668172:	mov    rdi,rax
  668175:	call   0x4d4f3c
  66817a:	mov    QWORD PTR [rbp-0x18],rax
  66817e:	cmp    QWORD PTR [rbp-0x18],0x0
  668183:	je     0x6681d1
  668185:	mov    rax,QWORD PTR [rbp-0x20]
  668189:	movzx  eax,WORD PTR [rax+0x5]
  66818d:	movzx  ebx,ax
  668190:	mov    rax,QWORD PTR [rbp-0x20]
  668194:	movzx  eax,BYTE PTR [rax+0x4]
  668198:	movzx  ecx,al
  66819b:	mov    rax,QWORD PTR [rbp-0x18]
  66819f:	mov    edx,DWORD PTR [rax+0x35c]
  6681a5:	mov    eax,DWORD PTR [rbp-0x2c]
  6681a8:	mov    DWORD PTR [rsp+0x8],0xffffffff
  6681b0:	mov    DWORD PTR [rsp],0xffffffff
  6681b7:	mov    r9d,0x2
  6681bd:	mov    r8d,ebx
  6681c0:	mov    esi,eax
  6681c2:	mov    rax,QWORD PTR [rip+0x18214e7]        # 0x1e896b0 ; reloc g_BuySell @ 0x2812b40
  6681c9:	mov    rdi,rax
  6681cc:	call   0x6fd142
  6681d1:	add    rsp,0x48
  6681d5:	pop    rbx
  6681d6:	leave
  6681d7:	ret


# ARCHIVE ENTRY: gs-architecture-static-20261003/evidence/network-func-6681d8.asm
; EH range 0x6681d8..0x6682d0, symbol KProtocolProcess::C2S_PlayerAddProperty(int, unsigned char*, int)
  6681d8:	push   rbp
  6681d9:	mov    rbp,rsp
  6681dc:	sub    rsp,0x30
  6681e0:	mov    QWORD PTR [rbp-0x18],rdi
  6681e4:	mov    DWORD PTR [rbp-0x1c],esi
  6681e7:	mov    QWORD PTR [rbp-0x28],rdx
  6681eb:	mov    DWORD PTR [rbp-0x2c],ecx
  6681ee:	mov    rax,QWORD PTR [rbp-0x28]
  6681f2:	mov    QWORD PTR [rbp-0x10],rax
  6681f6:	mov    rax,QWORD PTR [rip+0x18262cb]        # 0x1e8e4c8 ; reloc g_GlobalVariable @ 0x1f67ea0
  6681fd:	mov    rax,QWORD PTR [rax+0x12a9e0]
  668204:	mov    edx,DWORD PTR [rbp-0x1c]
  668207:	mov    esi,edx
  668209:	mov    rdi,rax
  66820c:	call   0x4d4f3c
  668211:	mov    QWORD PTR [rbp-0x8],rax
  668215:	cmp    QWORD PTR [rbp-0x8],0x0
  66821a:	je     0x6682ce
  668220:	mov    rax,QWORD PTR [rbp-0x8]
  668224:	add    rax,0x6838
  66822a:	mov    rdi,rax
  66822d:	call   0xaaa11c
  668232:	test   eax,eax
  668234:	setne  al
  668237:	test   al,al
  668239:	jne    0x6682cd
  66823f:	mov    rax,QWORD PTR [rbp-0x10]
  668243:	movzx  eax,WORD PTR [rax+0x1]
  668247:	movsx  edx,ax
  66824a:	mov    rax,QWORD PTR [rbp-0x8]
  66824e:	mov    esi,0x0
  668253:	mov    rdi,rax
  668256:	call   0x4e15de
  66825b:	mov    rax,QWORD PTR [rbp-0x10]
  66825f:	movzx  eax,WORD PTR [rax+0x3]
  668263:	movsx  edx,ax
  668266:	mov    rax,QWORD PTR [rbp-0x8]
  66826a:	mov    esi,0x1
  66826f:	mov    rdi,rax
  668272:	call   0x4e15de
  668277:	mov    rax,QWORD PTR [rbp-0x10]
  66827b:	movzx  eax,WORD PTR [rax+0x5]
  66827f:	movsx  edx,ax
  668282:	mov    rax,QWORD PTR [rbp-0x8]
  668286:	mov    esi,0x2
  66828b:	mov    rdi,rax
  66828e:	call   0x4e15de
  668293:	mov    rax,QWORD PTR [rbp-0x10]
  668297:	movzx  eax,WORD PTR [rax+0x7]
  66829b:	movsx  edx,ax
  66829e:	mov    rax,QWORD PTR [rbp-0x8]
  6682a2:	mov    esi,0x3
  6682a7:	mov    rdi,rax
  6682aa:	call   0x4e15de
  6682af:	mov    rax,QWORD PTR [rbp-0x10]
  6682b3:	movzx  eax,WORD PTR [rax+0x9]
  6682b7:	movsx  edx,ax
  6682ba:	mov    rax,QWORD PTR [rbp-0x8]
  6682be:	mov    esi,0x4
  6682c3:	mov    rdi,rax
  6682c6:	call   0x4e15de
  6682cb:	jmp    0x6682ce
  6682cd:	nop
  6682ce:	leave
  6682cf:	ret


# ARCHIVE ENTRY: gs-architecture-static-20261003/evidence/network-func-6682d0.asm
; EH range 0x6682d0..0x668a2a, symbol KProtocolProcess::C2S_SetQuickBar(int, unsigned char*, int)
  6682d0:	push   rbp
  6682d1:	mov    rbp,rsp
  6682d4:	push   rbx
  6682d5:	sub    rsp,0x88
  6682dc:	mov    QWORD PTR [rbp-0x78],rdi
  6682e0:	mov    DWORD PTR [rbp-0x7c],esi
  6682e3:	mov    QWORD PTR [rbp-0x88],rdx
  6682ea:	mov    DWORD PTR [rbp-0x8c],ecx
  6682f0:	mov    rax,QWORD PTR [rip+0x18261d1]        # 0x1e8e4c8 ; reloc g_GlobalVariable @ 0x1f67ea0
  6682f7:	mov    rax,QWORD PTR [rax+0x12a9e0]
  6682fe:	mov    edx,DWORD PTR [rbp-0x7c]
  668301:	mov    esi,edx
  668303:	mov    rdi,rax
  668306:	call   0x4d4f3c
  66830b:	mov    QWORD PTR [rbp-0x30],rax
  66830f:	mov    DWORD PTR [rbp-0x50],0x0
  668316:	mov    DWORD PTR [rbp-0x4c],0x0
  66831d:	mov    DWORD PTR [rbp-0x48],0x0
  668324:	mov    rax,QWORD PTR [rbp-0x30]
  668328:	mov    rdx,QWORD PTR [rax+0x5ccc]
  66832f:	mov    QWORD PTR [rbp-0x40],rdx
  668333:	mov    eax,DWORD PTR [rax+0x5cd4]
  668339:	mov    DWORD PTR [rbp-0x38],eax
  66833c:	mov    rax,QWORD PTR [rbp-0x30]
  668340:	mov    eax,DWORD PTR [rax+0x5ccc]
  668346:	cmp    eax,0x1
  668349:	jne    0x66845b
  66834f:	mov    ebx,DWORD PTR [rbp-0x38]
  668352:	mov    ecx,DWORD PTR [rbp-0x3c]
  668355:	mov    eax,DWORD PTR [rbp-0x40]
  668358:	movsxd rdx,eax
  66835b:	mov    rax,rdx
  66835e:	add    rax,rax
  668361:	add    rax,rdx
  668364:	shl    rax,0x3
  668368:	add    rax,0x3f0
  66836e:	add    rax,QWORD PTR [rbp-0x30]
  668372:	add    rax,0x8
  668376:	mov    edx,ebx
  668378:	mov    esi,ecx
  66837a:	mov    rdi,rax
  66837d:	call   0x74401a
  668382:	test   eax,eax
  668384:	jne    0x6683b1
  668386:	mov    rcx,QWORD PTR [rbp-0x50]
  66838a:	mov    esi,DWORD PTR [rbp-0x48]
  66838d:	mov    rbx,QWORD PTR [rbp-0x40]
  668391:	mov    edx,DWORD PTR [rbp-0x38]
  668394:	mov    rax,QWORD PTR [rbp-0x30]
  668398:	mov    r8d,esi
  66839b:	mov    rsi,rbx
  66839e:	mov    rdi,rax
  6683a1:	call   0x4ddd6c
  6683a6:	test   eax,eax
  6683a8:	je     0x6683b1
  6683aa:	mov    eax,0x1
  6683af:	jmp    0x6683b6
  6683b1:	mov    eax,0x0
  6683b6:	test   al,al
  6683b8:	je     0x6683d7
  6683ba:	mov    rax,QWORD PTR [rbp-0x30]
  6683be:	mov    rdx,QWORD PTR [rbp-0x50]
  6683c2:	mov    QWORD PTR [rax+0x5ccc],rdx
  6683c9:	mov    edx,DWORD PTR [rbp-0x48]
  6683cc:	mov    DWORD PTR [rax+0x5cd4],edx
  6683d2:	jmp    0x6685b6
  6683d7:	mov    rax,QWORD PTR [rbp-0x30]
  6683db:	lea    rdx,[rax+0x428]
  6683e2:	lea    rax,[rbp-0x60]
  6683e6:	mov    rsi,rax
  6683e9:	mov    rdi,rdx
  6683ec:	call   0x7444f2
  6683f1:	test   eax,eax
  6683f3:	setne  al
  6683f6:	test   al,al
  6683f8:	je     0x668a0a
  6683fe:	mov    DWORD PTR [rbp-0x40],0x2
  668405:	mov    eax,DWORD PTR [rbp-0x60]
  668408:	mov    DWORD PTR [rbp-0x3c],eax
  66840b:	mov    eax,DWORD PTR [rbp-0x5c]
  66840e:	mov    DWORD PTR [rbp-0x38],eax
  668411:	mov    rcx,QWORD PTR [rbp-0x50]
  668415:	mov    esi,DWORD PTR [rbp-0x48]
  668418:	mov    rbx,QWORD PTR [rbp-0x40]
  66841c:	mov    edx,DWORD PTR [rbp-0x38]
  66841f:	mov    rax,QWORD PTR [rbp-0x30]
  668423:	mov    r8d,esi
  668426:	mov    rsi,rbx
  668429:	mov    rdi,rax
  66842c:	call   0x4ddd6c
  668431:	test   eax,eax
  668433:	setne  al
  668436:	test   al,al
  668438:	je     0x668a0d
  66843e:	mov    rax,QWORD PTR [rbp-0x30]
  668442:	mov    rdx,QWORD PTR [rbp-0x50]
  668446:	mov    QWORD PTR [rax+0x5ccc],rdx
  66844d:	mov    edx,DWORD PTR [rbp-0x48]
  668450:	mov    DWORD PTR [rax+0x5cd4],edx
  668456:	jmp    0x6685b6
  66845b:	mov    rax,QWORD PTR [rbp-0x30]
  66845f:	mov    eax,DWORD PTR [rax+0x5ccc]
  668465:	cmp    eax,0x2
  668468:	je     0x66848c
  66846a:	mov    rax,QWORD PTR [rbp-0x30]
  66846e:	mov    eax,DWORD PTR [rax+0x5ccc]
  668474:	cmp    eax,0x3
  668477:	je     0x66848c
  668479:	mov    rax,QWORD PTR [rbp-0x30]
  66847d:	mov    eax,DWORD PTR [rax+0x5ccc]
  668483:	cmp    eax,0x7
  668486:	jne    0x6685b6
  66848c:	mov    ebx,DWORD PTR [rbp-0x38]
  66848f:	mov    ecx,DWORD PTR [rbp-0x3c]
  668492:	mov    eax,DWORD PTR [rbp-0x40]
  668495:	movsxd rdx,eax
  668498:	mov    rax,rdx
  66849b:	add    rax,rax
  66849e:	add    rax,rdx
  6684a1:	shl    rax,0x3
  6684a5:	add    rax,0x3f0
  6684ab:	add    rax,QWORD PTR [rbp-0x30]
  6684af:	add    rax,0x8
  6684b3:	mov    edx,ebx
  6684b5:	mov    esi,ecx
  6684b7:	mov    rdi,rax
  6684ba:	call   0x74401a
  6684bf:	test   eax,eax
  6684c1:	jne    0x6684ee
  6684c3:	mov    rcx,QWORD PTR [rbp-0x50]
  6684c7:	mov    esi,DWORD PTR [rbp-0x48]
  6684ca:	mov    rbx,QWORD PTR [rbp-0x40]
  6684ce:	mov    edx,DWORD PTR [rbp-0x38]
  6684d1:	mov    rax,QWORD PTR [rbp-0x30]
  6684d5:	mov    r8d,esi
  6684d8:	mov    rsi,rbx
  6684db:	mov    rdi,rax
  6684de:	call   0x4ddd6c
  6684e3:	test   eax,eax
  6684e5:	je     0x6684ee
  6684e7:	mov    eax,0x1
  6684ec:	jmp    0x6684f3
  6684ee:	mov    eax,0x0
  6684f3:	test   al,al
  6684f5:	je     0x668514
  6684f7:	mov    rax,QWORD PTR [rbp-0x30]
  6684fb:	mov    rdx,QWORD PTR [rbp-0x50]
  6684ff:	mov    QWORD PTR [rax+0x5ccc],rdx
  668506:	mov    edx,DWORD PTR [rbp-0x48]
  668509:	mov    DWORD PTR [rax+0x5cd4],edx
  66850f:	jmp    0x6685b6
  668514:	mov    rax,QWORD PTR [rbp-0x30]
  668518:	mov    eax,DWORD PTR [rax+0x5ccc]
  66851e:	movsxd rdx,eax
  668521:	mov    rax,rdx
  668524:	add    rax,rax
  668527:	add    rax,rdx
  66852a:	shl    rax,0x3
  66852e:	add    rax,0x3f0
  668534:	add    rax,QWORD PTR [rbp-0x30]
  668538:	lea    rdx,[rax+0x8]
  66853c:	lea    rax,[rbp-0x60]
  668540:	mov    rsi,rax
  668543:	mov    rdi,rdx
  668546:	call   0x7444f2
  66854b:	test   eax,eax
  66854d:	setne  al
  668550:	test   al,al
  668552:	je     0x668a10
  668558:	mov    rax,QWORD PTR [rbp-0x30]
  66855c:	mov    eax,DWORD PTR [rax+0x5ccc]
  668562:	mov    DWORD PTR [rbp-0x40],eax
  668565:	mov    eax,DWORD PTR [rbp-0x60]
  668568:	mov    DWORD PTR [rbp-0x3c],eax
  66856b:	mov    eax,DWORD PTR [rbp-0x5c]
  66856e:	mov    DWORD PTR [rbp-0x38],eax
  668571:	mov    rcx,QWORD PTR [rbp-0x50]
  668575:	mov    esi,DWORD PTR [rbp-0x48]
  668578:	mov    rbx,QWORD PTR [rbp-0x40]
  66857c:	mov    edx,DWORD PTR [rbp-0x38]
  66857f:	mov    rax,QWORD PTR [rbp-0x30]
  668583:	mov    r8d,esi
  668586:	mov    rsi,rbx
  668589:	mov    rdi,rax
  66858c:	call   0x4ddd6c
  668591:	test   eax,eax
  668593:	setne  al
  668596:	test   al,al
  668598:	je     0x668a13
  66859e:	mov    rax,QWORD PTR [rbp-0x30]
  6685a2:	mov    rdx,QWORD PTR [rbp-0x50]
  6685a6:	mov    QWORD PTR [rax+0x5ccc],rdx
  6685ad:	mov    edx,DWORD PTR [rbp-0x48]
  6685b0:	mov    DWORD PTR [rax+0x5cd4],edx
  6685b6:	cmp    QWORD PTR [rbp-0x30],0x0
  6685bb:	je     0x668a14
  6685c1:	mov    rax,QWORD PTR [rbp-0x88]
  6685c8:	mov    QWORD PTR [rbp-0x28],rax
  6685cc:	mov    rax,QWORD PTR [rbp-0x28]
  6685d0:	mov    eax,DWORD PTR [rax+0x1]
  6685d3:	and    eax,0x7
  6685d6:	mov    BYTE PTR [rbp-0x1f],al
  6685d9:	mov    rax,QWORD PTR [rbp-0x28]
  6685dd:	mov    eax,DWORD PTR [rax+0x1]
  6685e0:	and    eax,0x18
  6685e3:	sar    eax,0x3
  6685e6:	mov    BYTE PTR [rbp-0x20],al
  6685e9:	mov    rax,QWORD PTR [rbp-0x28]
  6685ed:	mov    eax,DWORD PTR [rax+0x1]
  6685f0:	and    eax,0xe0
  6685f5:	sar    eax,0x5
  6685f8:	mov    BYTE PTR [rbp-0x1e],al
  6685fb:	mov    rax,QWORD PTR [rbp-0x28]
  6685ff:	mov    eax,DWORD PTR [rax+0x1]
  668602:	sar    eax,0x8
  668605:	and    eax,0x3f
  668608:	mov    BYTE PTR [rbp-0x1d],al
  66860b:	mov    rax,QWORD PTR [rbp-0x28]
  66860f:	mov    eax,DWORD PTR [rax+0x5]
  668612:	mov    DWORD PTR [rbp-0x1c],eax
  668615:	cmp    DWORD PTR [rbp-0x1c],0xffffffff
  668619:	jne    0x668638
  66861b:	mov    rax,QWORD PTR [rbp-0x30]
  66861f:	mov    rdx,QWORD PTR [rbp-0x50]
  668623:	mov    QWORD PTR [rax+0x5ccc],rdx
  66862a:	mov    edx,DWORD PTR [rbp-0x48]
  66862d:	mov    DWORD PTR [rax+0x5cd4],edx
  668633:	jmp    0x668a14
  668638:	cmp    DWORD PTR [rbp-0x1c],0x0
  66863c:	je     0x6686bc
  66863e:	cmp    BYTE PTR [rbp-0x1e],0x4
  668642:	jne    0x66864c
  668644:	mov    eax,DWORD PTR [rbp-0x1c]
  668647:	mov    DWORD PTR [rbp-0x14],eax
  66864a:	jmp    0x668667
  66864c:	mov    eax,DWORD PTR [rbp-0x1c]
  66864f:	mov    rdx,QWORD PTR [rbp-0x30]
  668653:	add    rdx,0x3a8
  66865a:	mov    esi,eax
  66865c:	mov    rdi,rdx
  66865f:	call   0x765e16
  668664:	mov    DWORD PTR [rbp-0x14],eax
  668667:	movsx  edi,BYTE PTR [rbp-0x1d]
  66866b:	mov    edx,DWORD PTR [rbp-0x14]
  66866e:	movsx  ebx,BYTE PTR [rbp-0x1e]
  668672:	lea    rsi,[rbp-0x68]
  668676:	lea    rcx,[rbp-0x64]
  66867a:	mov    rax,QWORD PTR [rbp-0x30]
  66867e:	mov    r9d,edi
  668681:	mov    r8,rsi
  668684:	mov    esi,ebx
  668686:	mov    rdi,rax
  668689:	call   0x4de226
  66868e:	test   eax,eax
  668690:	setne  al
  668693:	test   al,al
  668695:	je     0x6686bc
  668697:	mov    edx,DWORD PTR [rbp-0x68]
  66869a:	mov    ebx,DWORD PTR [rbp-0x64]
  66869d:	mov    rax,QWORD PTR [rbp-0x30]
  6686a1:	mov    r9d,0x0
  6686a7:	mov    r8d,0x0
  6686ad:	mov    ecx,0x0
  6686b2:	mov    esi,ebx
  6686b4:	mov    rdi,rax
  6686b7:	call   0x4de50e
  6686bc:	cmp    BYTE PTR [rbp-0x1e],0x0
  6686c0:	je     0x6686cc
  6686c2:	cmp    BYTE PTR [rbp-0x1e],0x4
  6686c6:	jne    0x66893f
  6686cc:	mov    rax,QWORD PTR [rbp-0x30]
  6686d0:	mov    eax,DWORD PTR [rax+0x5ccc]
  6686d6:	cmp    eax,0x4
  6686d9:	jne    0x66881d
  6686df:	movsx  edx,BYTE PTR [rbp-0x20]
  6686e3:	movsx  eax,BYTE PTR [rbp-0x1f]
  6686e7:	mov    rbx,QWORD PTR [rbp-0x30]
  6686eb:	cdqe
  6686ed:	movsxd rcx,edx
  6686f0:	mov    rdx,rax
  6686f3:	add    rdx,rdx
  6686f6:	add    rdx,rax
  6686f9:	lea    rax,[rdx*4+0x0]
  668701:	mov    rdx,rax
  668704:	mov    rax,rcx
  668707:	add    rax,rax
  66870a:	add    rax,rcx
  66870d:	shl    rax,0x5
  668711:	lea    rax,[rdx+rax*1]
  668715:	lea    rax,[rbx+rax*1]
  668719:	add    rax,0x5b40
  66871f:	mov    eax,DWORD PTR [rax+0x4]
  668722:	test   eax,eax
  668724:	je     0x6687bc
  66872a:	mov    DWORD PTR [rbp-0x50],0x4
  668731:	movsx  edx,BYTE PTR [rbp-0x20]
  668735:	movsx  eax,BYTE PTR [rbp-0x1f]
  668739:	mov    rbx,QWORD PTR [rbp-0x30]
  66873d:	cdqe
  66873f:	movsxd rcx,edx
  668742:	mov    rdx,rax
  668745:	add    rdx,rdx
  668748:	add    rdx,rax
  66874b:	lea    rax,[rdx*4+0x0]
  668753:	mov    rdx,rax
  668756:	mov    rax,rcx
  668759:	add    rax,rax
  66875c:	add    rax,rcx
  66875f:	shl    rax,0x5
  668763:	lea    rax,[rdx+rax*1]
  668767:	lea    rax,[rbx+rax*1]
  66876b:	add    rax,0x5b40
  668771:	mov    eax,DWORD PTR [rax]
  668773:	mov    DWORD PTR [rbp-0x4c],eax
  668776:	movsx  edx,BYTE PTR [rbp-0x20]
  66877a:	movsx  eax,BYTE PTR [rbp-0x1f]
  66877e:	mov    rbx,QWORD PTR [rbp-0x30]
  668782:	cdqe
  668784:	movsxd rcx,edx
  668787:	mov    rdx,rax
  66878a:	add    rdx,rdx
  66878d:	add    rdx,rax
  668790:	lea    rax,[rdx*4+0x0]
  668798:	mov    rdx,rax
  66879b:	mov    rax,rcx
  66879e:	add    rax,rax
  6687a1:	add    rax,rcx
  6687a4:	shl    rax,0x5
  6687a8:	lea    rax,[rdx+rax*1]
  6687ac:	lea    rax,[rbx+rax*1]
  6687b0:	add    rax,0x5b40
  6687b6:	mov    eax,DWORD PTR [rax+0x4]
  6687b9:	mov    DWORD PTR [rbp-0x48],eax
  6687bc:	mov    rax,QWORD PTR [rbp-0x30]
  6687c0:	mov    eax,DWORD PTR [rax+0x5cd4]
  6687c6:	test   eax,eax
  6687c8:	jle    0x668800
  6687ca:	movsx  edi,BYTE PTR [rbp-0x1d]
  6687ce:	mov    rax,QWORD PTR [rbp-0x30]
  6687d2:	mov    esi,DWORD PTR [rax+0x5cd0]
  6687d8:	mov    rax,QWORD PTR [rbp-0x30]
  6687dc:	mov    eax,DWORD PTR [rax+0x5cd4]
  6687e2:	mov    ecx,eax
  6687e4:	movsx  edx,BYTE PTR [rbp-0x1f]
  6687e8:	movsx  ebx,BYTE PTR [rbp-0x20]
  6687ec:	mov    rax,QWORD PTR [rbp-0x30]
  6687f0:	mov    r9d,edi
  6687f3:	mov    r8d,esi
  6687f6:	mov    esi,ebx
  6687f8:	mov    rdi,rax
  6687fb:	call   0x4de50e
  668800:	mov    rax,QWORD PTR [rbp-0x30]
  668804:	mov    rdx,QWORD PTR [rbp-0x50]
  668808:	mov    QWORD PTR [rax+0x5ccc],rdx
  66880f:	mov    edx,DWORD PTR [rbp-0x48]
  668812:	mov    DWORD PTR [rax+0x5cd4],edx
  668818:	jmp    0x668a14
  66881d:	movsx  edx,BYTE PTR [rbp-0x20]
  668821:	movsx  eax,BYTE PTR [rbp-0x1f]
  668825:	mov    rbx,QWORD PTR [rbp-0x30]
  668829:	cdqe
  66882b:	movsxd rcx,edx
  66882e:	mov    rdx,rax
  668831:	add    rdx,rdx
  668834:	add    rdx,rax
  668837:	lea    rax,[rdx*4+0x0]
  66883f:	mov    rdx,rax
  668842:	mov    rax,rcx
  668845:	add    rax,rax
  668848:	add    rax,rcx
  66884b:	shl    rax,0x5
  66884f:	lea    rax,[rdx+rax*1]
  668853:	lea    rax,[rbx+rax*1]
  668857:	add    rax,0x5b40
  66885d:	mov    eax,DWORD PTR [rax+0x4]
  668860:	test   eax,eax
  668862:	je     0x668913
  668868:	mov    rax,QWORD PTR [rbp-0x30]
  66886c:	mov    DWORD PTR [rax+0x5ccc],0x4
  668876:	movsx  edx,BYTE PTR [rbp-0x20]
  66887a:	movsx  eax,BYTE PTR [rbp-0x1f]
  66887e:	mov    rbx,QWORD PTR [rbp-0x30]
  668882:	cdqe
  668884:	movsxd rcx,edx
  668887:	mov    rdx,rax
  66888a:	add    rdx,rdx
  66888d:	add    rdx,rax
  668890:	lea    rax,[rdx*4+0x0]
  668898:	mov    rdx,rax
  66889b:	mov    rax,rcx
  66889e:	add    rax,rax
  6688a1:	add    rax,rcx
  6688a4:	shl    rax,0x5
  6688a8:	lea    rax,[rdx+rax*1]
  6688ac:	lea    rax,[rbx+rax*1]
  6688b0:	add    rax,0x5b40
  6688b6:	mov    eax,DWORD PTR [rax]
  6688b8:	mov    edx,eax
  6688ba:	mov    rax,QWORD PTR [rbp-0x30]
  6688be:	mov    DWORD PTR [rax+0x5cd0],edx
  6688c4:	movsx  edx,BYTE PTR [rbp-0x20]
  6688c8:	movsx  eax,BYTE PTR [rbp-0x1f]
  6688cc:	mov    rbx,QWORD PTR [rbp-0x30]
  6688d0:	cdqe
  6688d2:	movsxd rcx,edx
  6688d5:	mov    rdx,rax
  6688d8:	add    rdx,rdx
  6688db:	add    rdx,rax
  6688de:	lea    rax,[rdx*4+0x0]
  6688e6:	mov    rdx,rax
  6688e9:	mov    rax,rcx
  6688ec:	add    rax,rax
  6688ef:	add    rax,rcx
  6688f2:	shl    rax,0x5
  6688f6:	lea    rax,[rdx+rax*1]
  6688fa:	lea    rax,[rbx+rax*1]
  6688fe:	add    rax,0x5b40
  668904:	mov    eax,DWORD PTR [rax+0x4]
  668907:	mov    edx,eax
  668909:	mov    rax,QWORD PTR [rbp-0x30]
  66890d:	mov    DWORD PTR [rax+0x5cd4],edx
  668913:	movsx  edi,BYTE PTR [rbp-0x1d]
  668917:	movsx  esi,BYTE PTR [rbp-0x1e]
  66891b:	movsx  edx,BYTE PTR [rbp-0x1f]
  66891f:	movsx  ebx,BYTE PTR [rbp-0x20]
  668923:	mov    ecx,DWORD PTR [rbp-0x1c]
  668926:	mov    rax,QWORD PTR [rbp-0x30]
  66892a:	mov    r9d,edi
  66892d:	mov    r8d,esi
  668930:	mov    esi,ebx
  668932:	mov    rdi,rax
  668935:	call   0x4de50e
  66893a:	jmp    0x668a14
  66893f:	mov    eax,DWORD PTR [rbp-0x1c]
  668942:	mov    rdx,QWORD PTR [rbp-0x30]
  668946:	add    rdx,0x3a8
  66894d:	mov    esi,eax
  66894f:	mov    rdi,rdx
  668952:	call   0x765e16
  668957:	mov    DWORD PTR [rbp-0x18],eax
  66895a:	cmp    DWORD PTR [rbp-0x18],0x0
  66895e:	jle    0x668a14
  668964:	mov    eax,DWORD PTR [rbp-0x18]
  668967:	mov    rcx,QWORD PTR [rbp-0x30]
  66896b:	movsxd rdx,eax
  66896e:	mov    rax,rdx
  668971:	shl    rax,0x2
  668975:	add    rax,rdx
  668978:	shl    rax,0x2
  66897c:	lea    rax,[rcx+rax*1]
  668980:	add    rax,0x640
  668986:	mov    eax,DWORD PTR [rax+0x14]
  668989:	cmp    eax,0x1
  66898c:	je     0x6689b8
  66898e:	mov    eax,DWORD PTR [rbp-0x18]
  668991:	mov    rcx,QWORD PTR [rbp-0x30]
  668995:	movsxd rdx,eax
  668998:	mov    rax,rdx
  66899b:	shl    rax,0x2
  66899f:	add    rax,rdx
  6689a2:	shl    rax,0x2
  6689a6:	lea    rax,[rcx+rax*1]
  6689aa:	add    rax,0x640
  6689b0:	mov    eax,DWORD PTR [rax+0x14]
  6689b3:	cmp    eax,0x2
  6689b6:	jne    0x668a14
  6689b8:	movsx  esi,BYTE PTR [rbp-0x1e]
  6689bc:	movsx  edx,BYTE PTR [rbp-0x1f]
  6689c0:	movsx  ebx,BYTE PTR [rbp-0x20]
  6689c4:	mov    ecx,DWORD PTR [rbp-0x1c]
  6689c7:	mov    rax,QWORD PTR [rbp-0x30]
  6689cb:	mov    r9d,0x0
  6689d1:	mov    r8d,esi
  6689d4:	mov    esi,ebx
  6689d6:	mov    rdi,rax
  6689d9:	call   0x4de50e
  6689de:	mov    rax,QWORD PTR [rbp-0x30]
  6689e2:	mov    DWORD PTR [rax+0x5ccc],0x0
  6689ec:	mov    rax,QWORD PTR [rbp-0x30]
  6689f0:	mov    DWORD PTR [rax+0x5cd0],0x0
  6689fa:	mov    rax,QWORD PTR [rbp-0x30]
  6689fe:	mov    DWORD PTR [rax+0x5cd4],0x0
  668a08:	jmp    0x668a14
  668a0a:	nop
  668a0b:	jmp    0x668a14
  668a0d:	nop
  668a0e:	jmp    0x668a14
  668a10:	nop
  668a11:	jmp    0x668a14
  668a13:	nop
  668a14:	mov    rax,QWORD PTR [rbp-0x30]
  668a18:	mov    rdi,rax
  668a1b:	call   0x4de4d6
  668a20:	add    rsp,0x88
  668a27:	pop    rbx
  668a28:	leave
  668a29:	ret


# ARCHIVE ENTRY: gs-architecture-static-20261003/evidence/network-func-668a2a.asm
; EH range 0x668a2a..0x668b88, symbol KProtocolProcess::C2S_PK(int, unsigned char*, int)
  668a2a:	push   rbp
  668a2b:	mov    rbp,rsp
  668a2e:	push   rbx
  668a2f:	sub    rsp,0x58
  668a33:	mov    QWORD PTR [rbp-0x48],rdi
  668a37:	mov    DWORD PTR [rbp-0x4c],esi
  668a3a:	mov    QWORD PTR [rbp-0x58],rdx
  668a3e:	mov    DWORD PTR [rbp-0x5c],ecx
  668a41:	mov    rax,QWORD PTR [rbp-0x58]
  668a45:	mov    QWORD PTR [rbp-0x40],rax
  668a49:	mov    rax,QWORD PTR [rip+0x1825a78]        # 0x1e8e4c8 ; reloc g_GlobalVariable @ 0x1f67ea0
  668a50:	mov    rax,QWORD PTR [rax+0x12a9e0]
  668a57:	mov    edx,DWORD PTR [rbp-0x4c]
  668a5a:	mov    esi,edx
  668a5c:	mov    rdi,rax
  668a5f:	call   0x4d4f3c
  668a64:	mov    QWORD PTR [rbp-0x38],rax
  668a68:	cmp    QWORD PTR [rbp-0x38],0x0
  668a6d:	je     0x668b7d
  668a73:	mov    rax,QWORD PTR [rbp-0x38]
  668a77:	mov    edx,DWORD PTR [rax+0x178]
  668a7d:	mov    rax,QWORD PTR [rip+0x1825a44]        # 0x1e8e4c8 ; reloc g_GlobalVariable @ 0x1f67ea0
  668a84:	mov    rax,QWORD PTR [rax+0x12a9e8]
  668a8b:	mov    esi,edx
  668a8d:	mov    rdi,rax
  668a90:	call   0x4bb42e
  668a95:	mov    QWORD PTR [rbp-0x30],rax
  668a99:	cmp    QWORD PTR [rbp-0x30],0x0
  668a9e:	je     0x668b80
  668aa4:	mov    rax,QWORD PTR [rbp-0x40]
  668aa8:	movzx  eax,BYTE PTR [rax+0x5]
  668aac:	movzx  eax,al
  668aaf:	cmp    eax,0x2
  668ab2:	je     0x668aff
  668ab4:	cmp    eax,0x6
  668ab7:	je     0x668b1b
  668ab9:	test   eax,eax
  668abb:	jne    0x668b81
  668ac1:	mov    rax,QWORD PTR [rbp-0x40]
  668ac5:	movzx  eax,BYTE PTR [rax+0x6]
  668ac9:	movzx  eax,al
  668acc:	mov    edx,eax
  668ace:	sar    edx,0x4
  668ad1:	mov    rax,QWORD PTR [rbp-0x40]
  668ad5:	movzx  eax,BYTE PTR [rax+0x6]
  668ad9:	movzx  eax,al
  668adc:	mov    ebx,eax
  668ade:	and    ebx,0xf
  668ae1:	mov    rax,QWORD PTR [rbp-0x38]
  668ae5:	add    rax,0x5fd0
  668aeb:	mov    ecx,0x0
  668af0:	mov    esi,ebx
  668af2:	mov    rdi,rax
  668af5:	call   0x5171a8
  668afa:	jmp    0x668b81
  668aff:	mov    rax,QWORD PTR [rbp-0x58]
  668b03:	mov    rdx,QWORD PTR [rbp-0x38]
  668b07:	add    rdx,0x5fd0
  668b0e:	mov    rsi,rax
  668b11:	mov    rdi,rdx
  668b14:	call   0x517880
  668b19:	jmp    0x668b81
  668b1b:	mov    rax,QWORD PTR [rbp-0x58]
  668b1f:	mov    QWORD PTR [rbp-0x28],rax
  668b23:	mov    rax,QWORD PTR [rbp-0x30]
  668b27:	mov    eax,DWORD PTR [rax+0x74]
  668b2a:	mov    DWORD PTR [rbp-0x1c],eax
  668b2d:	mov    rax,QWORD PTR [rbp-0x30]
  668b31:	mov    eax,DWORD PTR [rax+0x7c]
  668b34:	mov    DWORD PTR [rbp-0x18],eax
  668b37:	mov    rax,QWORD PTR [rbp-0x28]
  668b3b:	mov    ecx,DWORD PTR [rax+0x6]
  668b3e:	mov    edx,DWORD PTR [rbp-0x18]
  668b41:	mov    eax,DWORD PTR [rbp-0x1c]
  668b44:	mov    esi,eax
  668b46:	mov    rax,QWORD PTR [rip+0x1823e9b]        # 0x1e8c9e8 ; reloc g_GlobalFunction @ 0x210aec0
  668b4d:	lea    rdi,[rax+0x3420]
  668b54:	call   0x6417b0
  668b59:	mov    DWORD PTR [rbp-0x14],eax
  668b5c:	mov    rax,QWORD PTR [rbp-0x28]
  668b60:	mov    edx,DWORD PTR [rax+0xa]
  668b63:	mov    rax,QWORD PTR [rbp-0x38]
  668b67:	lea    rcx,[rax+0x5fd0]
  668b6e:	mov    eax,DWORD PTR [rbp-0x14]
  668b71:	mov    esi,eax
  668b73:	mov    rdi,rcx
  668b76:	call   0x517d62
  668b7b:	jmp    0x668b81
  668b7d:	nop
  668b7e:	jmp    0x668b81
  668b80:	nop
  668b81:	add    rsp,0x58
  668b85:	pop    rbx
  668b86:	leave
  668b87:	ret


# ARCHIVE ENTRY: gs-architecture-static-20261003/evidence/network-func-668b88.asm
; EH range 0x668b88..0x668da4, symbol KProtocolProcess::C2S_Team(int, unsigned char*, int)
  668b88:	push   rbp
  668b89:	mov    rbp,rsp
  668b8c:	sub    rsp,0x40
  668b90:	mov    QWORD PTR [rbp-0x28],rdi
  668b94:	mov    DWORD PTR [rbp-0x2c],esi
  668b97:	mov    QWORD PTR [rbp-0x38],rdx
  668b9b:	mov    DWORD PTR [rbp-0x3c],ecx
  668b9e:	mov    rax,QWORD PTR [rbp-0x38]
  668ba2:	mov    QWORD PTR [rbp-0x20],rax
  668ba6:	mov    rax,QWORD PTR [rip+0x182591b]        # 0x1e8e4c8 ; reloc g_GlobalVariable @ 0x1f67ea0
  668bad:	mov    rax,QWORD PTR [rax+0x12a9e0]
  668bb4:	mov    edx,DWORD PTR [rbp-0x2c]
  668bb7:	mov    esi,edx
  668bb9:	mov    rdi,rax
  668bbc:	call   0x4d4f3c
  668bc1:	mov    QWORD PTR [rbp-0x18],rax
  668bc5:	cmp    QWORD PTR [rbp-0x18],0x0
  668bca:	je     0x668da1
  668bd0:	mov    rax,QWORD PTR [rbp-0x20]
  668bd4:	movzx  eax,BYTE PTR [rax+0x1]
  668bd8:	movzx  eax,al
  668bdb:	cmp    eax,0xc
  668bde:	ja     0x668da2
  668be4:	mov    eax,eax
  668be6:	lea    rdx,[rax*4+0x0]
  668bee:	lea    rax,[rip+0xd4270b]        # 0x13ab300
  668bf5:	mov    eax,DWORD PTR [rdx+rax*1]
  668bf8:	movsxd rdx,eax
  668bfb:	lea    rax,[rip+0xd426fe]        # 0x13ab300
  668c02:	lea    rax,[rdx+rax*1]
  668c06:	jmp    rax
  668c08:	mov    rax,QWORD PTR [rbp-0x18]
  668c0c:	add    rax,0x5f28
  668c12:	mov    rdi,rax
  668c15:	call   0x53a278
  668c1a:	jmp    0x668da2
  668c1f:	mov    rax,QWORD PTR [rbp-0x18]
  668c23:	add    rax,0x5f28
  668c29:	mov    rdi,rax
  668c2c:	call   0x53a3b4
  668c31:	jmp    0x668da2
  668c36:	mov    rax,QWORD PTR [rbp-0x18]
  668c3a:	add    rax,0x5f28
  668c40:	mov    rdi,rax
  668c43:	call   0x53a4f6
  668c48:	jmp    0x668da2
  668c4d:	mov    rax,QWORD PTR [rbp-0x38]
  668c51:	mov    QWORD PTR [rbp-0x10],rax
  668c55:	mov    rax,QWORD PTR [rbp-0x10]
  668c59:	mov    eax,DWORD PTR [rax+0x2]
  668c5c:	mov    rdx,QWORD PTR [rbp-0x18]
  668c60:	add    rdx,0x5f28
  668c67:	mov    esi,eax
  668c69:	mov    rdi,rdx
  668c6c:	call   0x53ac92
  668c71:	jmp    0x668da2
  668c76:	mov    rax,QWORD PTR [rbp-0x38]
  668c7a:	mov    QWORD PTR [rbp-0x8],rax
  668c7e:	mov    rax,QWORD PTR [rbp-0x8]
  668c82:	mov    eax,DWORD PTR [rax+0x2]
  668c85:	mov    rdx,QWORD PTR [rbp-0x18]
  668c89:	add    rdx,0x5f28
  668c90:	mov    esi,eax
  668c92:	mov    rdi,rdx
  668c95:	call   0x53ad5c
  668c9a:	jmp    0x668da2
  668c9f:	mov    rax,QWORD PTR [rbp-0x18]
  668ca3:	add    rax,0x5f28
  668ca9:	mov    esi,0x0
  668cae:	mov    rdi,rax
  668cb1:	call   0x53a43c
  668cb6:	jmp    0x668da2
  668cbb:	mov    rax,QWORD PTR [rbp-0x20]
  668cbf:	mov    edx,DWORD PTR [rax+0x6]
  668cc2:	mov    rax,QWORD PTR [rbp-0x20]
  668cc6:	mov    eax,DWORD PTR [rax+0x2]
  668cc9:	mov    rcx,QWORD PTR [rbp-0x18]
  668ccd:	add    rcx,0x5f28
  668cd4:	mov    esi,eax
  668cd6:	mov    rdi,rcx
  668cd9:	call   0x53a5e8
  668cde:	jmp    0x668da2
  668ce3:	mov    rax,QWORD PTR [rbp-0x20]
  668ce7:	mov    eax,DWORD PTR [rax+0x2]
  668cea:	mov    rdx,QWORD PTR [rbp-0x18]
  668cee:	add    rdx,0x5f28
  668cf5:	mov    esi,eax
  668cf7:	mov    rdi,rdx
  668cfa:	call   0x53ab8a
  668cff:	jmp    0x668da2
  668d04:	mov    rax,QWORD PTR [rbp-0x20]
  668d08:	mov    edx,DWORD PTR [rax+0x6]
  668d0b:	mov    rax,QWORD PTR [rbp-0x20]
  668d0f:	mov    eax,DWORD PTR [rax+0x2]
  668d12:	mov    rcx,QWORD PTR [rbp-0x18]
  668d16:	add    rcx,0x5f28
  668d1d:	mov    esi,eax
  668d1f:	mov    rdi,rcx
  668d22:	call   0x53a8f8
  668d27:	jmp    0x668da2
  668d29:	mov    rax,QWORD PTR [rbp-0x20]
  668d2d:	mov    eax,DWORD PTR [rax+0x2]
  668d30:	mov    rdx,QWORD PTR [rbp-0x18]
  668d34:	add    rdx,0x5f28
  668d3b:	mov    esi,eax
  668d3d:	mov    rdi,rdx
  668d40:	call   0x53b02e
  668d45:	jmp    0x668da2
  668d47:	mov    rax,QWORD PTR [rbp-0x20]
  668d4b:	mov    eax,DWORD PTR [rax+0x6]
  668d4e:	mov    rdx,QWORD PTR [rbp-0x18]
  668d52:	add    rdx,0x5f28
  668d59:	mov    esi,eax
  668d5b:	mov    rdi,rdx
  668d5e:	call   0x53b190
  668d63:	jmp    0x668da2
  668d65:	mov    rax,QWORD PTR [rbp-0x20]
  668d69:	mov    eax,DWORD PTR [rax+0x6]
  668d6c:	mov    rdx,QWORD PTR [rbp-0x18]
  668d70:	add    rdx,0x5f28
  668d77:	mov    esi,eax
  668d79:	mov    rdi,rdx
  668d7c:	call   0x53b22a
  668d81:	jmp    0x668da2
  668d83:	mov    rax,QWORD PTR [rbp-0x20]
  668d87:	mov    eax,DWORD PTR [rax+0x6]
  668d8a:	mov    rdx,QWORD PTR [rbp-0x18]
  668d8e:	add    rdx,0x5f28
  668d95:	mov    esi,eax
  668d97:	mov    rdi,rdx
  668d9a:	call   0x53b288
  668d9f:	jmp    0x668da2
  668da1:	nop
  668da2:	leave
  668da3:	ret


# ARCHIVE ENTRY: gs-architecture-static-20261003/evidence/network-func-668da4.asm
; EH range 0x668da4..0x669114, symbol KProtocolProcess::C2S_ItemBeset(int, unsigned char*, int)
  668da4:	push   rbp
  668da5:	mov    rbp,rsp
  668da8:	push   rbx
  668da9:	sub    rsp,0x58
  668dad:	mov    QWORD PTR [rbp-0x38],rdi
  668db1:	mov    DWORD PTR [rbp-0x3c],esi
  668db4:	mov    QWORD PTR [rbp-0x48],rdx
  668db8:	mov    DWORD PTR [rbp-0x4c],ecx
  668dbb:	mov    rax,QWORD PTR [rbp-0x48]
  668dbf:	mov    QWORD PTR [rbp-0x30],rax
  668dc3:	mov    rax,QWORD PTR [rip+0x18256fe]        # 0x1e8e4c8 ; reloc g_GlobalVariable @ 0x1f67ea0
  668dca:	mov    rax,QWORD PTR [rax+0x12a9e0]
  668dd1:	mov    edx,DWORD PTR [rbp-0x3c]
  668dd4:	mov    esi,edx
  668dd6:	mov    rdi,rax
  668dd9:	call   0x4d4f3c
  668dde:	mov    QWORD PTR [rbp-0x28],rax
  668de2:	cmp    QWORD PTR [rbp-0x28],0x0
  668de7:	je     0x66910d
  668ded:	mov    rax,QWORD PTR [rip+0x18256d4]        # 0x1e8e4c8 ; reloc g_GlobalVariable @ 0x1f67ea0
  668df4:	mov    edx,DWORD PTR [rax+0x1c]
  668df7:	mov    rax,QWORD PTR [rbp-0x28]
  668dfb:	mov    eax,DWORD PTR [rax+0x871a4]
  668e01:	mov    ecx,edx
  668e03:	sub    ecx,eax
  668e05:	mov    eax,ecx
  668e07:	mov    DWORD PTR [rbp-0x1c],eax
  668e0a:	cmp    DWORD PTR [rbp-0x1c],0x2d
  668e0e:	jle    0x6690d6
  668e14:	cmp    DWORD PTR [rbp-0x1c],0x86
  668e1b:	jg     0x6690d6
  668e21:	mov    rax,QWORD PTR [rbp-0x30]
  668e25:	mov    eax,DWORD PTR [rax+0x1]
  668e28:	mov    rdx,QWORD PTR [rbp-0x28]
  668e2c:	add    rdx,0x3a8
  668e33:	mov    esi,eax
  668e35:	mov    rdi,rdx
  668e38:	call   0x765e16
  668e3d:	mov    DWORD PTR [rbp-0x18],eax
  668e40:	cmp    DWORD PTR [rbp-0x18],0x0
  668e44:	jle    0x6690d6
  668e4a:	mov    rax,QWORD PTR [rbp-0x30]
  668e4e:	mov    eax,DWORD PTR [rax+0x5]
  668e51:	test   eax,eax
  668e53:	je     0x668ee2
  668e59:	mov    rax,QWORD PTR [rbp-0x30]
  668e5d:	mov    eax,DWORD PTR [rax+0x5]
  668e60:	mov    rdx,QWORD PTR [rbp-0x28]
  668e64:	add    rdx,0x3a8
  668e6b:	mov    esi,eax
  668e6d:	mov    rdi,rdx
  668e70:	call   0x765e16
  668e75:	mov    DWORD PTR [rbp-0x14],eax
  668e78:	cmp    DWORD PTR [rbp-0x14],0x0
  668e7c:	jle    0x668ee2
  668e7e:	mov    eax,DWORD PTR [rbp-0x14]
  668e81:	mov    rcx,QWORD PTR [rbp-0x28]
  668e85:	movsxd rdx,eax
  668e88:	mov    rax,rdx
  668e8b:	shl    rax,0x2
  668e8f:	add    rax,rdx
  668e92:	shl    rax,0x2
  668e96:	lea    rax,[rcx+rax*1]
  668e9a:	add    rax,0x640
  668ea0:	mov    eax,DWORD PTR [rax+0x10]
  668ea3:	mov    ecx,eax
  668ea5:	mov    eax,DWORD PTR [rbp-0x18]
  668ea8:	mov    rbx,QWORD PTR [rbp-0x28]
  668eac:	movsxd rdx,eax
  668eaf:	mov    rax,rdx
  668eb2:	shl    rax,0x2
  668eb6:	add    rax,rdx
  668eb9:	shl    rax,0x2
  668ebd:	lea    rax,[rbx+rax*1]
  668ec1:	add    rax,0x640
  668ec7:	mov    edx,DWORD PTR [rax+0x10]
  668eca:	mov    eax,DWORD PTR [rbp-0x3c]
  668ecd:	mov    esi,eax
  668ecf:	mov    rax,QWORD PTR [rip+0x18255f2]        # 0x1e8e4c8 ; reloc g_GlobalVariable @ 0x1f67ea0
  668ed6:	lea    rdi,[rax+0x12b118]
  668edd:	call   0x7c78da
  668ee2:	mov    rax,QWORD PTR [rbp-0x30]
  668ee6:	mov    eax,DWORD PTR [rax+0x9]
  668ee9:	test   eax,eax
  668eeb:	je     0x668f7a
  668ef1:	mov    rax,QWORD PTR [rbp-0x30]
  668ef5:	mov    eax,DWORD PTR [rax+0x9]
  668ef8:	mov    rdx,QWORD PTR [rbp-0x28]
  668efc:	add    rdx,0x3a8
  668f03:	mov    esi,eax
  668f05:	mov    rdi,rdx
  668f08:	call   0x765e16
  668f0d:	mov    DWORD PTR [rbp-0x14],eax
  668f10:	cmp    DWORD PTR [rbp-0x14],0x0
  668f14:	jle    0x668f7a
  668f16:	mov    eax,DWORD PTR [rbp-0x14]
  668f19:	mov    rcx,QWORD PTR [rbp-0x28]
  668f1d:	movsxd rdx,eax
  668f20:	mov    rax,rdx
  668f23:	shl    rax,0x2
  668f27:	add    rax,rdx
  668f2a:	shl    rax,0x2
  668f2e:	lea    rax,[rcx+rax*1]
  668f32:	add    rax,0x640
  668f38:	mov    eax,DWORD PTR [rax+0x10]
  668f3b:	mov    ecx,eax
  668f3d:	mov    eax,DWORD PTR [rbp-0x18]
  668f40:	mov    rbx,QWORD PTR [rbp-0x28]
  668f44:	movsxd rdx,eax
  668f47:	mov    rax,rdx
  668f4a:	shl    rax,0x2
  668f4e:	add    rax,rdx
  668f51:	shl    rax,0x2
  668f55:	lea    rax,[rbx+rax*1]
  668f59:	add    rax,0x640
  668f5f:	mov    edx,DWORD PTR [rax+0x10]
  668f62:	mov    eax,DWORD PTR [rbp-0x3c]
  668f65:	mov    esi,eax
  668f67:	mov    rax,QWORD PTR [rip+0x182555a]        # 0x1e8e4c8 ; reloc g_GlobalVariable @ 0x1f67ea0
  668f6e:	lea    rdi,[rax+0x12b118]
  668f75:	call   0x7c78da
  668f7a:	mov    rax,QWORD PTR [rbp-0x30]
  668f7e:	mov    eax,DWORD PTR [rax+0xd]
  668f81:	test   eax,eax
  668f83:	je     0x669012
  668f89:	mov    rax,QWORD PTR [rbp-0x30]
  668f8d:	mov    eax,DWORD PTR [rax+0xd]
  668f90:	mov    rdx,QWORD PTR [rbp-0x28]
  668f94:	add    rdx,0x3a8
  668f9b:	mov    esi,eax
  668f9d:	mov    rdi,rdx
  668fa0:	call   0x765e16
  668fa5:	mov    DWORD PTR [rbp-0x14],eax
  668fa8:	cmp    DWORD PTR [rbp-0x14],0x0
  668fac:	jle    0x669012
  668fae:	mov    eax,DWORD PTR [rbp-0x14]
  668fb1:	mov    rcx,QWORD PTR [rbp-0x28]
  668fb5:	movsxd rdx,eax
  668fb8:	mov    rax,rdx
  668fbb:	shl    rax,0x2
  668fbf:	add    rax,rdx
  668fc2:	shl    rax,0x2
  668fc6:	lea    rax,[rcx+rax*1]
  668fca:	add    rax,0x640
  668fd0:	mov    eax,DWORD PTR [rax+0x10]
  668fd3:	mov    ecx,eax
  668fd5:	mov    eax,DWORD PTR [rbp-0x18]
  668fd8:	mov    rbx,QWORD PTR [rbp-0x28]
  668fdc:	movsxd rdx,eax
  668fdf:	mov    rax,rdx
  668fe2:	shl    rax,0x2
  668fe6:	add    rax,rdx
  668fe9:	shl    rax,0x2
  668fed:	lea    rax,[rbx+rax*1]
  668ff1:	add    rax,0x640
  668ff7:	mov    edx,DWORD PTR [rax+0x10]
  668ffa:	mov    eax,DWORD PTR [rbp-0x3c]
  668ffd:	mov    esi,eax
  668fff:	mov    rax,QWORD PTR [rip+0x18254c2]        # 0x1e8e4c8 ; reloc g_GlobalVariable @ 0x1f67ea0
  669006:	lea    rdi,[rax+0x12b118]
  66900d:	call   0x7c78da
  669012:	mov    eax,DWORD PTR [rbp-0x18]
  669015:	mov    rcx,QWORD PTR [rbp-0x28]
  669019:	movsxd rdx,eax
  66901c:	mov    rax,rdx
  66901f:	shl    rax,0x2
  669023:	add    rax,rdx
  669026:	shl    rax,0x2
  66902a:	lea    rax,[rcx+rax*1]
  66902e:	add    rax,0x640
  669034:	mov    esi,DWORD PTR [rax+0x1c]
  669037:	mov    eax,DWORD PTR [rbp-0x18]
  66903a:	mov    rcx,QWORD PTR [rbp-0x28]
  66903e:	movsxd rdx,eax
  669041:	mov    rax,rdx
  669044:	shl    rax,0x2
  669048:	add    rax,rdx
  66904b:	shl    rax,0x2
  66904f:	lea    rax,[rcx+rax*1]
  669053:	add    rax,0x640
  669059:	mov    ecx,DWORD PTR [rax+0x18]
  66905c:	mov    eax,DWORD PTR [rbp-0x18]
  66905f:	mov    rbx,QWORD PTR [rbp-0x28]
  669063:	movsxd rdx,eax
  669066:	mov    rax,rdx
  669069:	shl    rax,0x2
  66906d:	add    rax,rdx
  669070:	shl    rax,0x2
  669074:	lea    rax,[rbx+rax*1]
  669078:	add    rax,0x640
  66907e:	mov    ebx,DWORD PTR [rax+0x14]
  669081:	mov    eax,DWORD PTR [rbp-0x18]
  669084:	mov    rdi,QWORD PTR [rbp-0x28]
  669088:	movsxd rdx,eax
  66908b:	mov    rax,rdx
  66908e:	shl    rax,0x2
  669092:	add    rax,rdx
  669095:	shl    rax,0x2
  669099:	lea    rax,[rdi+rax*1]
  66909d:	add    rax,0x640
  6690a3:	mov    eax,DWORD PTR [rax+0x10]
  6690a6:	mov    rdx,QWORD PTR [rbp-0x28]
  6690aa:	mov    DWORD PTR [rsp+0x8],0x0
  6690b2:	mov    DWORD PTR [rsp],0x1
  6690b9:	mov    r9,rdx
  6690bc:	mov    r8d,esi
  6690bf:	mov    edx,ebx
  6690c1:	mov    esi,eax
  6690c3:	mov    rax,QWORD PTR [rip+0x182391e]        # 0x1e8c9e8 ; reloc g_GlobalFunction @ 0x210aec0
  6690ca:	lea    rdi,[rax+0x2950]
  6690d1:	call   0x64b422
  6690d6:	mov    rax,QWORD PTR [rbp-0x28]
  6690da:	mov    eax,DWORD PTR [rax+0x2fc]
  6690e0:	mov    ecx,0x0
  6690e5:	mov    edx,0x14
  6690ea:	mov    esi,eax
  6690ec:	mov    rax,QWORD PTR [rip+0x18238f5]        # 0x1e8c9e8 ; reloc g_GlobalFunction @ 0x210aec0
  6690f3:	lea    rdi,[rax+0x2950]
  6690fa:	call   0x64f77a
  6690ff:	mov    rax,QWORD PTR [rbp-0x28]
  669103:	mov    DWORD PTR [rax+0x871a4],0x0
  66910d:	add    rsp,0x58
  669111:	pop    rbx
  669112:	leave
  669113:	ret


# ARCHIVE ENTRY: gs-architecture-static-20261003/evidence/network-func-669114.asm
; EH range 0x669114..0x6691a4, symbol KProtocolProcess::C2S_ItemCompose(int, unsigned char*, int)
  669114:	push   rbp
  669115:	mov    rbp,rsp
  669118:	sub    rsp,0x40
  66911c:	mov    QWORD PTR [rbp-0x28],rdi
  669120:	mov    DWORD PTR [rbp-0x2c],esi
  669123:	mov    QWORD PTR [rbp-0x38],rdx
  669127:	mov    DWORD PTR [rbp-0x3c],ecx
  66912a:	mov    rax,QWORD PTR [rbp-0x38]
  66912e:	mov    QWORD PTR [rbp-0x18],rax
  669132:	mov    rax,QWORD PTR [rip+0x182538f]        # 0x1e8e4c8 ; reloc g_GlobalVariable @ 0x1f67ea0
  669139:	mov    rax,QWORD PTR [rax+0x12a9e0]
  669140:	mov    edx,DWORD PTR [rbp-0x2c]
  669143:	mov    esi,edx
  669145:	mov    rdi,rax
  669148:	call   0x4d4f3c
  66914d:	mov    QWORD PTR [rbp-0x10],rax
  669151:	cmp    QWORD PTR [rbp-0x10],0x0
  669156:	je     0x6691a2
  669158:	mov    rax,QWORD PTR [rbp-0x18]
  66915c:	mov    eax,DWORD PTR [rax+0x1]
  66915f:	and    eax,0xffff
  669164:	mov    DWORD PTR [rbp-0x4],eax
  669167:	cmp    DWORD PTR [rbp-0x4],0x0
  66916b:	jne    0x66918d
  66916d:	mov    rax,QWORD PTR [rbp-0x10]
  669171:	mov    rdi,rax
  669174:	call   0x4e6c5c
  669179:	mov    rax,QWORD PTR [rbp-0x10]
  66917d:	add    rax,0x6058
  669183:	mov    rdi,rax
  669186:	call   0x688146
  66918b:	jmp    0x6691a2
  66918d:	mov    rax,QWORD PTR [rbp-0x18]
  669191:	mov    edx,DWORD PTR [rax+0x1]
  669194:	mov    rax,QWORD PTR [rbp-0x10]
  669198:	mov    esi,edx
  66919a:	mov    rdi,rax
  66919d:	call   0x4e6bc6
  6691a2:	leave
  6691a3:	ret


# ARCHIVE ENTRY: gs-architecture-static-20261003/evidence/network-func-6691a4.asm
; EH range 0x6691a4..0x66923a, symbol KProtocolProcess::C2S_ItemEnhance2(int, unsigned char*, int)
  6691a4:	push   rbp
  6691a5:	mov    rbp,rsp
  6691a8:	sub    rsp,0x40
  6691ac:	mov    QWORD PTR [rbp-0x28],rdi
  6691b0:	mov    DWORD PTR [rbp-0x2c],esi
  6691b3:	mov    QWORD PTR [rbp-0x38],rdx
  6691b7:	mov    DWORD PTR [rbp-0x3c],ecx
  6691ba:	mov    rax,QWORD PTR [rbp-0x38]
  6691be:	mov    QWORD PTR [rbp-0x20],rax
  6691c2:	mov    rax,QWORD PTR [rip+0x18252ff]        # 0x1e8e4c8 ; reloc g_GlobalVariable @ 0x1f67ea0
  6691c9:	mov    rax,QWORD PTR [rax+0x12a9e0]
  6691d0:	mov    edx,DWORD PTR [rbp-0x2c]
  6691d3:	mov    esi,edx
  6691d5:	mov    rdi,rax
  6691d8:	call   0x4d4f3c
  6691dd:	mov    QWORD PTR [rbp-0x18],rax
  6691e1:	cmp    QWORD PTR [rbp-0x18],0x0
  6691e6:	je     0x669237
  6691e8:	mov    rax,QWORD PTR [rbp-0x20]
  6691ec:	movzx  eax,BYTE PTR [rax+0x1]
  6691f0:	movzx  eax,al
  6691f3:	mov    DWORD PTR [rbp-0xc],eax
  6691f6:	mov    eax,DWORD PTR [rbp-0xc]
  6691f9:	mov    esi,eax
  6691fb:	mov    rax,QWORD PTR [rip+0x18252c6]        # 0x1e8e4c8 ; reloc g_GlobalVariable @ 0x1f67ea0
  669202:	lea    rdi,[rax+0x12ea68]
  669209:	call   0xc0a8ee
  66920e:	mov    QWORD PTR [rbp-0x8],rax
  669212:	cmp    QWORD PTR [rbp-0x8],0x0
  669217:	je     0x669237
  669219:	mov    rax,QWORD PTR [rbp-0x8]
  66921d:	mov    rax,QWORD PTR [rax]
  669220:	add    rax,0x18
  669224:	mov    rax,QWORD PTR [rax]
  669227:	mov    rcx,QWORD PTR [rbp-0x18]
  66922b:	mov    rdx,QWORD PTR [rbp-0x8]
  66922f:	mov    rsi,rcx
  669232:	mov    rdi,rdx
  669235:	call   rax
  669237:	leave
  669238:	ret
  669239:	nop


# ARCHIVE ENTRY: gs-architecture-static-20261003/evidence/network-func-66923a.asm
; EH range 0x66923a..0x6692ce, symbol KProtocolProcess::C2S_CleanEnhance2Room(int, unsigned char*, int)
  66923a:	push   rbp
  66923b:	mov    rbp,rsp
  66923e:	sub    rsp,0x30
  669242:	mov    QWORD PTR [rbp-0x18],rdi
  669246:	mov    DWORD PTR [rbp-0x1c],esi
  669249:	mov    QWORD PTR [rbp-0x28],rdx
  66924d:	mov    DWORD PTR [rbp-0x2c],ecx
  669250:	mov    rax,QWORD PTR [rbp-0x28]
  669254:	mov    QWORD PTR [rbp-0x10],rax
  669258:	mov    rax,QWORD PTR [rip+0x1825269]        # 0x1e8e4c8 ; reloc g_GlobalVariable @ 0x1f67ea0
  66925f:	mov    rax,QWORD PTR [rax+0x12a9e0]
  669266:	mov    edx,DWORD PTR [rbp-0x1c]
  669269:	mov    esi,edx
  66926b:	mov    rdi,rax
  66926e:	call   0x4d4f3c
  669273:	mov    QWORD PTR [rbp-0x8],rax
  669277:	cmp    QWORD PTR [rbp-0x8],0x0
  66927c:	je     0x6692cb
  66927e:	mov    rax,QWORD PTR [rbp-0x10]
  669282:	movzx  eax,BYTE PTR [rax+0x1]
  669286:	test   al,al
  669288:	jne    0x6692a6
  66928a:	mov    rax,QWORD PTR [rbp-0x8]
  66928e:	mov    rsi,rax
  669291:	mov    rax,QWORD PTR [rip+0x1825230]        # 0x1e8e4c8 ; reloc g_GlobalVariable @ 0x1f67ea0
  669298:	lea    rdi,[rax+0x12ea68]
  66929f:	call   0xc0aaa0
  6692a4:	jmp    0x6692cb
  6692a6:	mov    rax,QWORD PTR [rbp-0x10]
  6692aa:	movzx  eax,WORD PTR [rax+0x2]
  6692ae:	movsx  edx,ax
  6692b1:	mov    rax,QWORD PTR [rbp-0x8]
  6692b5:	mov    rsi,rax
  6692b8:	mov    rax,QWORD PTR [rip+0x1825209]        # 0x1e8e4c8 ; reloc g_GlobalVariable @ 0x1f67ea0
  6692bf:	lea    rdi,[rax+0x12ea68]
  6692c6:	call   0xc0aaec
  6692cb:	leave
  6692cc:	ret
  6692cd:	nop


# ARCHIVE ENTRY: gs-architecture-static-20261003/evidence/network-func-6692ce.asm
; EH range 0x6692ce..0x6694ca, symbol KProtocolProcess::C2S_CollectionOper(int, unsigned char*, int)
  6692ce:	push   rbp
  6692cf:	mov    rbp,rsp
  6692d2:	push   rbx
  6692d3:	sub    rsp,0x48
  6692d7:	mov    QWORD PTR [rbp-0x38],rdi
  6692db:	mov    DWORD PTR [rbp-0x3c],esi
  6692de:	mov    QWORD PTR [rbp-0x48],rdx
  6692e2:	mov    DWORD PTR [rbp-0x4c],ecx
  6692e5:	mov    rax,QWORD PTR [rbp-0x48]
  6692e9:	mov    QWORD PTR [rbp-0x28],rax
  6692ed:	mov    rax,QWORD PTR [rip+0x18251d4]        # 0x1e8e4c8 ; reloc g_GlobalVariable @ 0x1f67ea0
  6692f4:	mov    rax,QWORD PTR [rax+0x12a9e0]
  6692fb:	mov    edx,DWORD PTR [rbp-0x3c]
  6692fe:	mov    esi,edx
  669300:	mov    rdi,rax
  669303:	call   0x4d4f3c
  669308:	mov    QWORD PTR [rbp-0x20],rax
  66930c:	mov    rax,QWORD PTR [rbp-0x28]
  669310:	movzx  eax,BYTE PTR [rax+0x2]
  669314:	movzx  eax,al
  669317:	mov    esi,eax
  669319:	mov    rax,QWORD PTR [rip+0x18251a8]        # 0x1e8e4c8 ; reloc g_GlobalVariable @ 0x1f67ea0
  669320:	lea    rdi,[rax+0x12ea98]
  669327:	call   0xbdc7cc
  66932c:	mov    QWORD PTR [rbp-0x18],rax
  669330:	cmp    QWORD PTR [rbp-0x18],0x0
  669335:	je     0x6694bf
  66933b:	cmp    QWORD PTR [rbp-0x20],0x0
  669340:	je     0x6694c2
  669346:	mov    rax,QWORD PTR [rbp-0x28]
  66934a:	movzx  eax,BYTE PTR [rax+0x1]
  66934e:	movzx  eax,al
  669351:	cmp    eax,0x1
  669354:	je     0x669435
  66935a:	cmp    eax,0x1
  66935d:	jg     0x669368
  66935f:	test   eax,eax
  669361:	je     0x66937f
  669363:	jmp    0x6694c3
  669368:	cmp    eax,0x2
  66936b:	je     0x669496
  669371:	cmp    eax,0x3
  669374:	je     0x669400
  66937a:	jmp    0x6694c3
  66937f:	mov    rax,QWORD PTR [rbp-0x28]
  669383:	movzx  eax,BYTE PTR [rax+0x2]
  669387:	cmp    al,0x1
  669389:	jne    0x6693c8
  66938b:	mov    rax,QWORD PTR [rbp-0x18]
  66938f:	mov    rax,QWORD PTR [rax]
  669392:	add    rax,0x18
  669396:	mov    rax,QWORD PTR [rax]
  669399:	mov    rdx,QWORD PTR [rbp-0x28]
  66939d:	lea    rdi,[rdx+0x8]
  6693a1:	mov    rdx,QWORD PTR [rbp-0x28]
  6693a5:	movzx  edx,BYTE PTR [rdx+0x7]
  6693a9:	movzx  ecx,dl
  6693ac:	mov    rdx,QWORD PTR [rbp-0x28]
  6693b0:	mov    edx,DWORD PTR [rdx+0x3]
  6693b3:	mov    rsi,QWORD PTR [rbp-0x20]
  6693b7:	mov    rbx,QWORD PTR [rbp-0x18]
  6693bb:	mov    r8,rdi
  6693be:	mov    rdi,rbx
  6693c1:	call   rax
  6693c3:	jmp    0x6694c3
  6693c8:	mov    rax,QWORD PTR [rbp-0x18]
  6693cc:	mov    rax,QWORD PTR [rax]
  6693cf:	add    rax,0x18
  6693d3:	mov    rax,QWORD PTR [rax]
  6693d6:	mov    rdx,QWORD PTR [rbp-0x28]
  6693da:	movzx  edx,BYTE PTR [rdx+0x7]
  6693de:	movzx  ecx,dl
  6693e1:	mov    rdx,QWORD PTR [rbp-0x28]
  6693e5:	mov    edx,DWORD PTR [rdx+0x3]
  6693e8:	mov    rsi,QWORD PTR [rbp-0x20]
  6693ec:	mov    rbx,QWORD PTR [rbp-0x18]
  6693f0:	mov    r8d,0x0
  6693f6:	mov    rdi,rbx
  6693f9:	call   rax
  6693fb:	jmp    0x6694c3
  669400:	mov    rax,QWORD PTR [rbp-0x18]
  669404:	mov    rax,QWORD PTR [rax]
  669407:	add    rax,0x30
  66940b:	mov    rax,QWORD PTR [rax]
  66940e:	mov    rdx,QWORD PTR [rbp-0x28]
  669412:	lea    rcx,[rdx+0x8]
  669416:	mov    rdx,QWORD PTR [rbp-0x28]
  66941a:	mov    edx,DWORD PTR [rdx+0x3]
  66941d:	mov    rsi,QWORD PTR [rbp-0x20]
  669421:	mov    rbx,QWORD PTR [rbp-0x18]
  669425:	mov    r8d,0x0
  66942b:	mov    rdi,rbx
  66942e:	call   rax
  669430:	jmp    0x6694c3
  669435:	mov    rax,QWORD PTR [rbp-0x28]
  669439:	movzx  eax,BYTE PTR [rax+0x2]
  66943d:	cmp    al,0x1
  66943f:	jne    0x66946d
  669441:	mov    rax,QWORD PTR [rbp-0x18]
  669445:	mov    rax,QWORD PTR [rax]
  669448:	add    rax,0x28
  66944c:	mov    rax,QWORD PTR [rax]
  66944f:	mov    rdx,QWORD PTR [rbp-0x28]
  669453:	lea    rcx,[rdx+0x8]
  669457:	mov    rdx,QWORD PTR [rbp-0x28]
  66945b:	mov    edx,DWORD PTR [rdx+0x3]
  66945e:	mov    rsi,QWORD PTR [rbp-0x20]
  669462:	mov    rbx,QWORD PTR [rbp-0x18]
  669466:	mov    rdi,rbx
  669469:	call   rax
  66946b:	jmp    0x6694c3
  66946d:	mov    rax,QWORD PTR [rbp-0x18]
  669471:	mov    rax,QWORD PTR [rax]
  669474:	add    rax,0x28
  669478:	mov    rax,QWORD PTR [rax]
  66947b:	mov    rdx,QWORD PTR [rbp-0x28]
  66947f:	mov    edx,DWORD PTR [rdx+0x3]
  669482:	mov    rsi,QWORD PTR [rbp-0x20]
  669486:	mov    rbx,QWORD PTR [rbp-0x18]
  66948a:	mov    ecx,0x0
  66948f:	mov    rdi,rbx
  669492:	call   rax
  669494:	jmp    0x6694c3
  669496:	mov    rax,QWORD PTR [rbp-0x18]
  66949a:	mov    rax,QWORD PTR [rax]
  66949d:	add    rax,0x20
  6694a1:	mov    rax,QWORD PTR [rax]
  6694a4:	mov    rdx,QWORD PTR [rbp-0x28]
  6694a8:	mov    edx,DWORD PTR [rdx+0x3]
  6694ab:	mov    rsi,QWORD PTR [rbp-0x20]
  6694af:	mov    rbx,QWORD PTR [rbp-0x18]
  6694b3:	mov    ecx,0x0
  6694b8:	mov    rdi,rbx
  6694bb:	call   rax
  6694bd:	jmp    0x6694c3
  6694bf:	nop
  6694c0:	jmp    0x6694c3
  6694c2:	nop
  6694c3:	add    rsp,0x48
  6694c7:	pop    rbx
  6694c8:	leave
  6694c9:	ret


# ARCHIVE ENTRY: gs-architecture-static-20261003/evidence/network-func-6694ca.asm
; EH range 0x6694ca..0x669520, symbol KProtocolProcess::C2S_StoneEpurate(int, unsigned char*, int)
  6694ca:	push   rbp
  6694cb:	mov    rbp,rsp
  6694ce:	push   rbx
  6694cf:	sub    rsp,0x38
  6694d3:	mov    QWORD PTR [rbp-0x28],rdi
  6694d7:	mov    DWORD PTR [rbp-0x2c],esi
  6694da:	mov    QWORD PTR [rbp-0x38],rdx
  6694de:	mov    DWORD PTR [rbp-0x3c],ecx
  6694e1:	mov    rax,QWORD PTR [rbp-0x38]
  6694e5:	mov    QWORD PTR [rbp-0x18],rax
  6694e9:	mov    rax,QWORD PTR [rbp-0x18]
  6694ed:	mov    ebx,DWORD PTR [rax+0x9]
  6694f0:	mov    rax,QWORD PTR [rbp-0x18]
  6694f4:	mov    ecx,DWORD PTR [rax+0x5]
  6694f7:	mov    rax,QWORD PTR [rbp-0x18]
  6694fb:	mov    edx,DWORD PTR [rax+0x1]
  6694fe:	mov    eax,DWORD PTR [rbp-0x2c]
  669501:	mov    r8d,ebx
  669504:	mov    esi,eax
  669506:	mov    rax,QWORD PTR [rip+0x1824fbb]        # 0x1e8e4c8 ; reloc g_GlobalVariable @ 0x1f67ea0
  66950d:	lea    rdi,[rax+0x12cd18]
  669514:	call   0x7ce1b8
  669519:	add    rsp,0x38
  66951d:	pop    rbx
  66951e:	leave
  66951f:	ret


# ARCHIVE ENTRY: gs-architecture-static-20261003/evidence/network-func-669520.asm
; EH range 0x669520..0x669582, symbol KProtocolProcess::C2S_StuffEpurate(int, unsigned char*, int)
  669520:	push   rbp
  669521:	mov    rbp,rsp
  669524:	push   rbx
  669525:	sub    rsp,0x38
  669529:	mov    QWORD PTR [rbp-0x28],rdi
  66952d:	mov    DWORD PTR [rbp-0x2c],esi
  669530:	mov    QWORD PTR [rbp-0x38],rdx
  669534:	mov    DWORD PTR [rbp-0x3c],ecx
  669537:	mov    rax,QWORD PTR [rbp-0x38]
  66953b:	mov    QWORD PTR [rbp-0x18],rax
  66953f:	mov    rax,QWORD PTR [rbp-0x18]
  669543:	movzx  eax,BYTE PTR [rax+0x3]
  669547:	movsx  ebx,al
  66954a:	mov    rax,QWORD PTR [rbp-0x18]
  66954e:	movzx  eax,BYTE PTR [rax+0x2]
  669552:	movsx  ecx,al
  669555:	mov    rax,QWORD PTR [rbp-0x18]
  669559:	movzx  eax,BYTE PTR [rax+0x1]
  66955d:	movsx  edx,al
  669560:	mov    eax,DWORD PTR [rbp-0x2c]
  669563:	mov    r8d,ebx
  669566:	mov    esi,eax
  669568:	mov    rax,QWORD PTR [rip+0x1824f59]        # 0x1e8e4c8 ; reloc g_GlobalVariable @ 0x1f67ea0
  66956f:	lea    rdi,[rax+0x12cd18]
  669576:	call   0x7ce68a
  66957b:	add    rsp,0x38
  66957f:	pop    rbx
  669580:	leave
  669581:	ret


# ARCHIVE ENTRY: gs-architecture-static-20261003/evidence/network-func-669582.asm
; EH range 0x669582..0x6695de, symbol KProtocolProcess::C2S_IdentifyItem(int, unsigned char*, int)
  669582:	push   rbp
  669583:	mov    rbp,rsp
  669586:	sub    rsp,0x30
  66958a:	mov    QWORD PTR [rbp-0x18],rdi
  66958e:	mov    DWORD PTR [rbp-0x1c],esi
  669591:	mov    QWORD PTR [rbp-0x28],rdx
  669595:	mov    DWORD PTR [rbp-0x2c],ecx
  669598:	mov    rax,QWORD PTR [rip+0x1824f29]        # 0x1e8e4c8 ; reloc g_GlobalVariable @ 0x1f67ea0
  66959f:	mov    rax,QWORD PTR [rax+0x12a9e0]
  6695a6:	mov    edx,DWORD PTR [rbp-0x1c]
  6695a9:	mov    esi,edx
  6695ab:	mov    rdi,rax
  6695ae:	call   0x4d4f3c
  6695b3:	mov    QWORD PTR [rbp-0x10],rax
  6695b7:	cmp    QWORD PTR [rbp-0x10],0x0
  6695bc:	je     0x6695db
  6695be:	mov    rax,QWORD PTR [rbp-0x28]
  6695c2:	mov    QWORD PTR [rbp-0x8],rax
  6695c6:	mov    rax,QWORD PTR [rbp-0x8]
  6695ca:	mov    edx,DWORD PTR [rax+0x1]
  6695cd:	mov    rax,QWORD PTR [rbp-0x10]
  6695d1:	mov    esi,edx
  6695d3:	mov    rdi,rax
  6695d6:	call   0x4dd336
  6695db:	leave
  6695dc:	ret
  6695dd:	nop


# ARCHIVE ENTRY: gs-architecture-static-20261003/evidence/network-func-6695de.asm
; EH range 0x6695de..0x6696be, symbol KProtocolProcess::C2S_CatchLifeSkill(int, unsigned char*, int)
  6695de:	push   rbp
  6695df:	mov    rbp,rsp
  6695e2:	sub    rsp,0x40
  6695e6:	mov    QWORD PTR [rbp-0x28],rdi
  6695ea:	mov    DWORD PTR [rbp-0x2c],esi
  6695ed:	mov    QWORD PTR [rbp-0x38],rdx
  6695f1:	mov    DWORD PTR [rbp-0x3c],ecx
  6695f4:	mov    rax,QWORD PTR [rip+0x1824ecd]        # 0x1e8e4c8 ; reloc g_GlobalVariable @ 0x1f67ea0
  6695fb:	mov    rax,QWORD PTR [rax+0x12a9e0]
  669602:	mov    edx,DWORD PTR [rbp-0x2c]
  669605:	mov    esi,edx
  669607:	mov    rdi,rax
  66960a:	call   0x4d4f3c
  66960f:	mov    QWORD PTR [rbp-0x18],rax
  669613:	cmp    QWORD PTR [rbp-0x18],0x0
  669618:	je     0x6696bb
  66961e:	mov    rax,QWORD PTR [rbp-0x18]
  669622:	mov    eax,DWORD PTR [rax+0x47114]
  669628:	test   eax,eax
  66962a:	je     0x6696bb
  669630:	mov    rax,QWORD PTR [rbp-0x38]
  669634:	mov    QWORD PTR [rbp-0x10],rax
  669638:	mov    rax,QWORD PTR [rbp-0x10]
  66963c:	mov    edx,DWORD PTR [rax+0x1]
  66963f:	mov    rax,QWORD PTR [rbp-0x18]
  669643:	mov    DWORD PTR [rax+0x47118],edx
  669649:	mov    rax,QWORD PTR [rbp-0x10]
  66964d:	mov    edx,DWORD PTR [rax+0x5]
  669650:	mov    rax,QWORD PTR [rbp-0x18]
  669654:	mov    DWORD PTR [rax+0x4711c],edx
  66965a:	mov    rax,QWORD PTR [rbp-0x18]
  66965e:	mov    edx,DWORD PTR [rax+0x47114]
  669664:	mov    rax,QWORD PTR [rip+0x1824e5d]        # 0x1e8e4c8 ; reloc g_GlobalVariable @ 0x1f67ea0
  66966b:	mov    rax,QWORD PTR [rax+0x12a9f8]
  669672:	mov    esi,edx
  669674:	mov    rdi,rax
  669677:	call   0x4f3e80
  66967c:	mov    QWORD PTR [rbp-0x8],rax
  669680:	cmp    QWORD PTR [rbp-0x8],0x0
  669685:	je     0x6696bb
  669687:	mov    rax,QWORD PTR [rbp-0x8]
  66968b:	mov    edx,DWORD PTR [rax+0x574]
  669691:	mov    rax,QWORD PTR [rbp-0x18]
  669695:	mov    r9d,0x1
  66969b:	lea    r8,[rip+0xd41c92]        # 0x13ab334
  6696a2:	lea    rcx,[rip+0xd41c8c]        # 0x13ab335 ; 'OnCatchLifeSkill'
  6696a9:	mov    rsi,rax
  6696ac:	mov    rax,QWORD PTR [rip+0x1823335]        # 0x1e8c9e8 ; reloc g_GlobalFunction @ 0x210aec0
  6696b3:	mov    rdi,rax
  6696b6:	call   0x4b170c
  6696bb:	leave
  6696bc:	ret
  6696bd:	nop


# ARCHIVE ENTRY: gs-architecture-static-20261003/evidence/network-func-6696be.asm
; EH range 0x6696be..0x669716, symbol KProtocolProcess::C2S_TradeApplyStart(int, unsigned char*, int)
  6696be:	push   rbp
  6696bf:	mov    rbp,rsp
  6696c2:	sub    rsp,0x30
  6696c6:	mov    QWORD PTR [rbp-0x18],rdi
  6696ca:	mov    DWORD PTR [rbp-0x1c],esi
  6696cd:	mov    QWORD PTR [rbp-0x28],rdx
  6696d1:	mov    DWORD PTR [rbp-0x2c],ecx
  6696d4:	mov    rax,QWORD PTR [rip+0x1824ded]        # 0x1e8e4c8 ; reloc g_GlobalVariable @ 0x1f67ea0
  6696db:	mov    rax,QWORD PTR [rax+0x12a9e0]
  6696e2:	mov    edx,DWORD PTR [rbp-0x1c]
  6696e5:	mov    esi,edx
  6696e7:	mov    rdi,rax
  6696ea:	call   0x4d4f3c
  6696ef:	mov    QWORD PTR [rbp-0x8],rax
  6696f3:	cmp    QWORD PTR [rbp-0x8],0x0
  6696f8:	je     0x669714
  6696fa:	mov    rax,QWORD PTR [rbp-0x28]
  6696fe:	mov    rdx,QWORD PTR [rbp-0x8]
  669702:	add    rdx,0x5148
  669709:	mov    rsi,rax
  66970c:	mov    rdi,rdx
  66970f:	call   0x5426ea
  669714:	leave
  669715:	ret


# ARCHIVE ENTRY: gs-architecture-static-20261003/evidence/network-func-669716.asm
; EH range 0x669716..0x66976e, symbol KProtocolProcess::C2S_TradeReplyStart(int, unsigned char*, int)
  669716:	push   rbp
  669717:	mov    rbp,rsp
  66971a:	sub    rsp,0x30
  66971e:	mov    QWORD PTR [rbp-0x18],rdi
  669722:	mov    DWORD PTR [rbp-0x1c],esi
  669725:	mov    QWORD PTR [rbp-0x28],rdx
  669729:	mov    DWORD PTR [rbp-0x2c],ecx
  66972c:	mov    rax,QWORD PTR [rip+0x1824d95]        # 0x1e8e4c8 ; reloc g_GlobalVariable @ 0x1f67ea0
  669733:	mov    rax,QWORD PTR [rax+0x12a9e0]
  66973a:	mov    edx,DWORD PTR [rbp-0x1c]
  66973d:	mov    esi,edx
  66973f:	mov    rdi,rax
  669742:	call   0x4d4f3c
  669747:	mov    QWORD PTR [rbp-0x8],rax
  66974b:	cmp    QWORD PTR [rbp-0x8],0x0
  669750:	je     0x66976c
  669752:	mov    rax,QWORD PTR [rbp-0x28]
  669756:	mov    rdx,QWORD PTR [rbp-0x8]
  66975a:	add    rdx,0x5148
  669761:	mov    rsi,rax
  669764:	mov    rdi,rdx
  669767:	call   0x54245e
  66976c:	leave
  66976d:	ret


# ARCHIVE ENTRY: gs-architecture-static-20261003/evidence/network-func-66976e.asm
; EH range 0x66976e..0x6697c6, symbol KProtocolProcess::C2S_TradePutItem(int, unsigned char*, int)
  66976e:	push   rbp
  66976f:	mov    rbp,rsp
  669772:	sub    rsp,0x30
  669776:	mov    QWORD PTR [rbp-0x18],rdi
  66977a:	mov    DWORD PTR [rbp-0x1c],esi
  66977d:	mov    QWORD PTR [rbp-0x28],rdx
  669781:	mov    DWORD PTR [rbp-0x2c],ecx
  669784:	mov    rax,QWORD PTR [rip+0x1824d3d]        # 0x1e8e4c8 ; reloc g_GlobalVariable @ 0x1f67ea0
  66978b:	mov    rax,QWORD PTR [rax+0x12a9e0]
  669792:	mov    edx,DWORD PTR [rbp-0x1c]
  669795:	mov    esi,edx
  669797:	mov    rdi,rax
  66979a:	call   0x4d4f3c
  66979f:	mov    QWORD PTR [rbp-0x8],rax
  6697a3:	cmp    QWORD PTR [rbp-0x8],0x0
  6697a8:	je     0x6697c4
  6697aa:	mov    rax,QWORD PTR [rbp-0x28]
  6697ae:	mov    rdx,QWORD PTR [rbp-0x8]
  6697b2:	add    rdx,0x5148
  6697b9:	mov    rsi,rax
  6697bc:	mov    rdi,rdx
  6697bf:	call   0x541b7e
  6697c4:	leave
  6697c5:	ret


# ARCHIVE ENTRY: gs-architecture-static-20261003/evidence/network-func-6697c6.asm
; EH range 0x6697c6..0x66981e, symbol KProtocolProcess::C2S_TradeGetItem(int, unsigned char*, int)
  6697c6:	push   rbp
  6697c7:	mov    rbp,rsp
  6697ca:	sub    rsp,0x30
  6697ce:	mov    QWORD PTR [rbp-0x18],rdi
  6697d2:	mov    DWORD PTR [rbp-0x1c],esi
  6697d5:	mov    QWORD PTR [rbp-0x28],rdx
  6697d9:	mov    DWORD PTR [rbp-0x2c],ecx
  6697dc:	mov    rax,QWORD PTR [rip+0x1824ce5]        # 0x1e8e4c8 ; reloc g_GlobalVariable @ 0x1f67ea0
  6697e3:	mov    rax,QWORD PTR [rax+0x12a9e0]
  6697ea:	mov    edx,DWORD PTR [rbp-0x1c]
  6697ed:	mov    esi,edx
  6697ef:	mov    rdi,rax
  6697f2:	call   0x4d4f3c
  6697f7:	mov    QWORD PTR [rbp-0x8],rax
  6697fb:	cmp    QWORD PTR [rbp-0x8],0x0
  669800:	je     0x66981c
  669802:	mov    rax,QWORD PTR [rbp-0x28]
  669806:	mov    rdx,QWORD PTR [rbp-0x8]
  66980a:	add    rdx,0x5148
  669811:	mov    rsi,rax
  669814:	mov    rdi,rdx
  669817:	call   0x541e4c
  66981c:	leave
  66981d:	ret


# ARCHIVE ENTRY: gs-architecture-static-20261003/evidence/network-func-66981e.asm
; EH range 0x66981e..0x669876, symbol KProtocolProcess::C2S_TradeMonySync(int, unsigned char*, int)
  66981e:	push   rbp
  66981f:	mov    rbp,rsp
  669822:	sub    rsp,0x30
  669826:	mov    QWORD PTR [rbp-0x18],rdi
  66982a:	mov    DWORD PTR [rbp-0x1c],esi
  66982d:	mov    QWORD PTR [rbp-0x28],rdx
  669831:	mov    DWORD PTR [rbp-0x2c],ecx
  669834:	mov    rax,QWORD PTR [rip+0x1824c8d]        # 0x1e8e4c8 ; reloc g_GlobalVariable @ 0x1f67ea0
  66983b:	mov    rax,QWORD PTR [rax+0x12a9e0]
  669842:	mov    edx,DWORD PTR [rbp-0x1c]
  669845:	mov    esi,edx
  669847:	mov    rdi,rax
  66984a:	call   0x4d4f3c
  66984f:	mov    QWORD PTR [rbp-0x8],rax
  669853:	cmp    QWORD PTR [rbp-0x8],0x0
  669858:	je     0x669874
  66985a:	mov    rax,QWORD PTR [rbp-0x28]
  66985e:	mov    rdx,QWORD PTR [rbp-0x8]
  669862:	add    rdx,0x5148
  669869:	mov    rsi,rax
  66986c:	mov    rdi,rdx
  66986f:	call   0x541fb8
  669874:	leave
  669875:	ret


# ARCHIVE ENTRY: gs-architecture-static-20261003/evidence/network-func-669876.asm
; EH range 0x669876..0x6698ce, symbol KProtocolProcess::C2S_TradeStateChange(int, unsigned char*, int)
  669876:	push   rbp
  669877:	mov    rbp,rsp
  66987a:	sub    rsp,0x30
  66987e:	mov    QWORD PTR [rbp-0x18],rdi
  669882:	mov    DWORD PTR [rbp-0x1c],esi
  669885:	mov    QWORD PTR [rbp-0x28],rdx
  669889:	mov    DWORD PTR [rbp-0x2c],ecx
  66988c:	mov    rax,QWORD PTR [rip+0x1824c35]        # 0x1e8e4c8 ; reloc g_GlobalVariable @ 0x1f67ea0
  669893:	mov    rax,QWORD PTR [rax+0x12a9e0]
  66989a:	mov    edx,DWORD PTR [rbp-0x1c]
  66989d:	mov    esi,edx
  66989f:	mov    rdi,rax
  6698a2:	call   0x4d4f3c
  6698a7:	mov    QWORD PTR [rbp-0x8],rax
  6698ab:	cmp    QWORD PTR [rbp-0x8],0x0
  6698b0:	je     0x6698cc
  6698b2:	mov    rax,QWORD PTR [rbp-0x28]
  6698b6:	mov    rdx,QWORD PTR [rbp-0x8]
  6698ba:	add    rdx,0x5148
  6698c1:	mov    rsi,rax
  6698c4:	mov    rdi,rdx
  6698c7:	call   0x54289c
  6698cc:	leave
  6698cd:	ret


# ARCHIVE ENTRY: gs-architecture-static-20261003/evidence/network-func-6698ce.asm
; EH range 0x6698ce..0x66999e, symbol KProtocolProcess::C2S_ExchangeMoney(int, unsigned char*, int)
  6698ce:	push   rbp
  6698cf:	mov    rbp,rsp
  6698d2:	push   rbx
  6698d3:	sub    rsp,0x38
  6698d7:	mov    QWORD PTR [rbp-0x28],rdi
  6698db:	mov    DWORD PTR [rbp-0x2c],esi
  6698de:	mov    QWORD PTR [rbp-0x38],rdx
  6698e2:	mov    DWORD PTR [rbp-0x3c],ecx
  6698e5:	mov    rax,QWORD PTR [rbp-0x38]
  6698e9:	mov    QWORD PTR [rbp-0x20],rax
  6698ed:	mov    rax,QWORD PTR [rbp-0x20]
  6698f1:	movzx  eax,BYTE PTR [rax+0x1]
  6698f5:	cmp    al,0x2
  6698f7:	je     0x669909
  6698f9:	mov    rax,QWORD PTR [rbp-0x20]
  6698fd:	movzx  eax,BYTE PTR [rax+0x1]
  669901:	cmp    al,0x3
  669903:	jne    0x66998f
  669909:	mov    rax,QWORD PTR [rbp-0x20]
  66990d:	movzx  eax,BYTE PTR [rax+0x2]
  669911:	cmp    al,0x2
  669913:	je     0x669921
  669915:	mov    rax,QWORD PTR [rbp-0x20]
  669919:	movzx  eax,BYTE PTR [rax+0x2]
  66991d:	cmp    al,0x3
  66991f:	jne    0x669992
  669921:	mov    rax,QWORD PTR [rbp-0x20]
  669925:	movzx  edx,BYTE PTR [rax+0x1]
  669929:	mov    rax,QWORD PTR [rbp-0x20]
  66992d:	movzx  eax,BYTE PTR [rax+0x2]
  669931:	cmp    dl,al
  669933:	je     0x669995
  669935:	mov    rax,QWORD PTR [rip+0x1824b8c]        # 0x1e8e4c8 ; reloc g_GlobalVariable @ 0x1f67ea0
  66993c:	mov    rax,QWORD PTR [rax+0x12a9e0]
  669943:	mov    edx,DWORD PTR [rbp-0x2c]
  669946:	mov    esi,edx
  669948:	mov    rdi,rax
  66994b:	call   0x4d4f3c
  669950:	mov    QWORD PTR [rbp-0x18],rax
  669954:	cmp    QWORD PTR [rbp-0x18],0x0
  669959:	je     0x669996
  66995b:	mov    rax,QWORD PTR [rbp-0x20]
  66995f:	mov    ecx,DWORD PTR [rax+0x3]
  669962:	mov    rax,QWORD PTR [rbp-0x20]
  669966:	movzx  eax,BYTE PTR [rax+0x2]
  66996a:	movzx  edx,al
  66996d:	mov    rax,QWORD PTR [rbp-0x20]
  669971:	movzx  eax,BYTE PTR [rax+0x1]
  669975:	movzx  eax,al
  669978:	mov    rbx,QWORD PTR [rbp-0x18]
  66997c:	add    rbx,0x3a8
  669983:	mov    esi,eax
  669985:	mov    rdi,rbx
  669988:	call   0x7662fc
  66998d:	jmp    0x669996
  66998f:	nop
  669990:	jmp    0x669996
  669992:	nop
  669993:	jmp    0x669996
  669995:	nop
  669996:	add    rsp,0x38
  66999a:	pop    rbx
  66999b:	leave
  66999c:	ret
  66999d:	nop


# ARCHIVE ENTRY: gs-architecture-static-20261003/evidence/network-func-66999e.asm
; EH range 0x66999e..0x669ca4, symbol KProtocolProcess::C2S_BoxOperation(int, unsigned char*, int)
  66999e:	push   rbp
  66999f:	mov    rbp,rsp
  6699a2:	sub    rsp,0x50
  6699a6:	mov    QWORD PTR [rbp-0x38],rdi
  6699aa:	mov    DWORD PTR [rbp-0x3c],esi
  6699ad:	mov    QWORD PTR [rbp-0x48],rdx
  6699b1:	mov    DWORD PTR [rbp-0x4c],ecx
  6699b4:	mov    DWORD PTR [rbp-0x24],0x0
  6699bb:	mov    rax,QWORD PTR [rbp-0x48]
  6699bf:	mov    QWORD PTR [rbp-0x20],rax
  6699c3:	mov    rax,QWORD PTR [rip+0x1824afe]        # 0x1e8e4c8 ; reloc g_GlobalVariable @ 0x1f67ea0
  6699ca:	mov    rax,QWORD PTR [rax+0x12a9e0]
  6699d1:	mov    edx,DWORD PTR [rbp-0x3c]
  6699d4:	mov    esi,edx
  6699d6:	mov    rdi,rax
  6699d9:	call   0x4d4f3c
  6699de:	mov    QWORD PTR [rbp-0x18],rax
  6699e2:	cmp    QWORD PTR [rbp-0x18],0x0
  6699e7:	je     0x669c9e
  6699ed:	mov    rax,QWORD PTR [rbp-0x18]
  6699f1:	add    rax,0x3a8
  6699f7:	mov    QWORD PTR [rbp-0x10],rax
  6699fb:	cmp    QWORD PTR [rbp-0x10],0x0
  669a00:	je     0x669ca1
  669a06:	lea    rsi,[rip+0xd41939]        # 0x13ab346
  669a0d:	mov    rax,QWORD PTR [rip+0x182388c]        # 0x1e8d2a0 ; reloc g_LuaScript @ 0x2111080
  669a14:	mov    rdi,rax
  669a17:	call   0x6f648c
  669a1c:	mov    QWORD PTR [rbp-0x8],rax
  669a20:	cmp    QWORD PTR [rbp-0x8],0x0
  669a25:	jne    0x669a4e
  669a27:	mov    rax,QWORD PTR [rip+0x1823792]        # 0x1e8d1c0 ; reloc g_strTable @ 0x49043e0
  669a2e:	lea    rax,[rax+0x35700]
  669a35:	lea    rsi,[rip+0xd4190a]        # 0x13ab346
  669a3c:	mov    rdi,rax
  669a3f:	mov    eax,0x0
  669a44:	call   0xf5ef64
  669a49:	jmp    0x669ca2
  669a4e:	mov    rax,QWORD PTR [rbp-0x18]
  669a52:	mov    rdi,rax
  669a55:	call   0x4dcef4
  669a5a:	cvtsi2sd xmm0,eax
  669a5e:	mov    rax,QWORD PTR [rbp-0x8]
  669a62:	mov    rdi,rax
  669a65:	call   0xf67ba6
  669a6a:	mov    rax,QWORD PTR [rbp-0x8]
  669a6e:	lea    rsi,[rip+0xd41306]        # 0x13aad7b ; 'PlayerIndex'
  669a75:	mov    rdi,rax
  669a78:	call   0xf67aaa
  669a7d:	mov    rax,QWORD PTR [rbp-0x18]
  669a81:	mov    rdi,rax
  669a84:	call   0x4b9eca
  669a89:	mov    eax,eax
  669a8b:	test   rax,rax
  669a8e:	js     0x669a97
  669a90:	cvtsi2sd xmm0,rax
  669a95:	jmp    0x669aac
  669a97:	mov    rdx,rax
  669a9a:	shr    rdx,1
  669a9d:	and    eax,0x1
  669aa0:	or     rdx,rax
  669aa3:	cvtsi2sd xmm0,rdx
  669aa8:	addsd  xmm0,xmm0
  669aac:	mov    rax,QWORD PTR [rbp-0x8]
  669ab0:	mov    rdi,rax
  669ab3:	call   0xf67ba6
  669ab8:	mov    rax,QWORD PTR [rbp-0x8]
  669abc:	lea    rsi,[rip+0xd4189d]        # 0x13ab360 ; 'PlayerId'
  669ac3:	mov    rdi,rax
  669ac6:	call   0xf67aaa
  669acb:	mov    rax,QWORD PTR [rbp-0x20]
  669acf:	movzx  eax,BYTE PTR [rax+0x1]
  669ad3:	movzx  eax,al
  669ad6:	cmp    eax,0x8
  669ad9:	ja     0x669ca2
  669adf:	mov    eax,eax
  669ae1:	lea    rdx,[rax*4+0x0]
  669ae9:	lea    rax,[rip+0xd4187c]        # 0x13ab36c
  669af0:	mov    eax,DWORD PTR [rdx+rax*1]
  669af3:	movsxd rdx,eax
  669af6:	lea    rax,[rip+0xd4186f]        # 0x13ab36c
  669afd:	lea    rax,[rdx+rax*1]
  669b01:	jmp    rax
  669b03:	mov    rax,QWORD PTR [rbp-0x10]
  669b07:	mov    rdi,rax
  669b0a:	call   0x672568
  669b0f:	jmp    0x669ca2
  669b14:	mov    rax,QWORD PTR [rbp-0x20]
  669b18:	lea    rdx,[rax+0x2]
  669b1c:	mov    rax,QWORD PTR [rbp-0x10]
  669b20:	mov    rsi,rdx
  669b23:	mov    rdi,rax
  669b26:	call   0x76c020
  669b2b:	jmp    0x669ca2
  669b30:	mov    rax,QWORD PTR [rbp-0x20]
  669b34:	lea    rdx,[rax+0x2]
  669b38:	mov    rax,QWORD PTR [rbp-0x10]
  669b3c:	mov    rsi,rdx
  669b3f:	mov    rdi,rax
  669b42:	call   0x76c476
  669b47:	jmp    0x669ca2
  669b4c:	mov    rax,QWORD PTR [rbp-0x20]
  669b50:	lea    rdx,[rax+0x42]
  669b54:	mov    rax,QWORD PTR [rbp-0x20]
  669b58:	lea    rcx,[rax+0x2]
  669b5c:	mov    rax,QWORD PTR [rbp-0x10]
  669b60:	mov    rsi,rcx
  669b63:	mov    rdi,rax
  669b66:	call   0x76c754
  669b6b:	jmp    0x669ca2
  669b70:	mov    rax,QWORD PTR [rbp-0x20]
  669b74:	lea    rcx,[rax+0x42]
  669b78:	lea    rax,[rbp-0x24]
  669b7c:	mov    edx,0x4
  669b81:	mov    rsi,rcx
  669b84:	mov    rdi,rax
  669b87:	call   0x44bfc8
  669b8c:	mov    edx,DWORD PTR [rbp-0x24]
  669b8f:	mov    rax,QWORD PTR [rbp-0x20]
  669b93:	lea    rcx,[rax+0x2]
  669b97:	mov    rax,QWORD PTR [rbp-0x10]
  669b9b:	mov    rsi,rcx
  669b9e:	mov    rdi,rax
  669ba1:	call   0x76cc54
  669ba6:	jmp    0x669ca2
  669bab:	mov    rax,QWORD PTR [rbp-0x20]
  669baf:	lea    rcx,[rax+0x42]
  669bb3:	lea    rax,[rbp-0x24]
  669bb7:	mov    edx,0x4
  669bbc:	mov    rsi,rcx
  669bbf:	mov    rdi,rax
  669bc2:	call   0x44bfc8
  669bc7:	mov    edx,DWORD PTR [rbp-0x24]
  669bca:	mov    rax,QWORD PTR [rbp-0x20]
  669bce:	lea    rcx,[rax+0x2]
  669bd2:	mov    rax,QWORD PTR [rbp-0x10]
  669bd6:	mov    rsi,rcx
  669bd9:	mov    rdi,rax
  669bdc:	call   0x76cfbe
  669be1:	jmp    0x669ca2
  669be6:	mov    rax,QWORD PTR [rbp-0x10]
  669bea:	mov    rdi,rax
  669bed:	call   0x76c186
  669bf2:	jmp    0x669ca2
  669bf7:	mov    rax,QWORD PTR [rbp-0x20]
  669bfb:	lea    rcx,[rax+0x2]
  669bff:	lea    rax,[rbp-0x28]
  669c03:	mov    edx,0x4
  669c08:	mov    rsi,rcx
  669c0b:	mov    rdi,rax
  669c0e:	call   0x44bfc8
  669c13:	mov    edx,DWORD PTR [rbp-0x28]
  669c16:	mov    rax,QWORD PTR [rbp-0x10]
  669c1a:	mov    esi,edx
  669c1c:	mov    rdi,rax
  669c1f:	call   0x76c952
  669c24:	jmp    0x669ca2
  669c26:	mov    rax,QWORD PTR [rbp-0x20]
  669c2a:	lea    rcx,[rax+0x2]
  669c2e:	lea    rax,[rbp-0x2c]
  669c32:	mov    edx,0x4
  669c37:	mov    rsi,rcx
  669c3a:	mov    rdi,rax
  669c3d:	call   0x44bfc8
  669c42:	mov    eax,DWORD PTR [rbp-0x2c]
  669c45:	cmp    eax,0x1
  669c48:	je     0x669c74
  669c4a:	cmp    eax,0x1
  669c4d:	jb     0x669c5b
  669c4f:	cmp    eax,0x2
  669c52:	je     0x669c82
  669c54:	cmp    eax,0x3
  669c57:	je     0x669c90
  669c59:	jmp    0x669ca2
  669c5b:	mov    rax,QWORD PTR [rbp-0x20]
  669c5f:	lea    rdx,[rax+0x42]
  669c63:	mov    rax,QWORD PTR [rbp-0x10]
  669c67:	mov    rsi,rdx
  669c6a:	mov    rdi,rax
  669c6d:	call   0x76c3d2
  669c72:	jmp    0x669ca2
  669c74:	mov    rax,QWORD PTR [rbp-0x10]
  669c78:	mov    rdi,rax
  669c7b:	call   0x76c6ac
  669c80:	jmp    0x669ca2
  669c82:	mov    rax,QWORD PTR [rbp-0x10]
  669c86:	mov    rdi,rax
  669c89:	call   0x76cf0a
  669c8e:	jmp    0x669ca2
  669c90:	mov    rax,QWORD PTR [rbp-0x10]
  669c94:	mov    rdi,rax
  669c97:	call   0x76d2c6
  669c9c:	jmp    0x669ca2
  669c9e:	nop
  669c9f:	jmp    0x669ca2
  669ca1:	nop
  669ca2:	leave
  669ca3:	ret


# ARCHIVE ENTRY: gs-architecture-static-20261003/evidence/network-func-669ca4.asm
; EH range 0x669ca4..0x669e22, symbol KProtocolProcess::C2S_ViewEquip(int, unsigned char*, int)
  669ca4:	push   rbp
  669ca5:	mov    rbp,rsp
  669ca8:	push   rbx
  669ca9:	sub    rsp,0x58
  669cad:	mov    QWORD PTR [rbp-0x48],rdi
  669cb1:	mov    DWORD PTR [rbp-0x4c],esi
  669cb4:	mov    QWORD PTR [rbp-0x58],rdx
  669cb8:	mov    DWORD PTR [rbp-0x5c],ecx
  669cbb:	mov    rax,QWORD PTR [rip+0x1824806]        # 0x1e8e4c8 ; reloc g_GlobalVariable @ 0x1f67ea0
  669cc2:	mov    rax,QWORD PTR [rax+0x12a9e0]
  669cc9:	mov    edx,DWORD PTR [rbp-0x4c]
  669ccc:	mov    esi,edx
  669cce:	mov    rdi,rax
  669cd1:	call   0x4d4f3c
  669cd6:	mov    QWORD PTR [rbp-0x40],rax
  669cda:	cmp    QWORD PTR [rbp-0x40],0x0
  669cdf:	je     0x669e07
  669ce5:	mov    rax,QWORD PTR [rbp-0x40]
  669ce9:	mov    edx,DWORD PTR [rax+0x178]
  669cef:	mov    rax,QWORD PTR [rip+0x18247d2]        # 0x1e8e4c8 ; reloc g_GlobalVariable @ 0x1f67ea0
  669cf6:	mov    rax,QWORD PTR [rax+0x12a9e8]
  669cfd:	mov    esi,edx
  669cff:	mov    rdi,rax
  669d02:	call   0x4bb42e
  669d07:	mov    QWORD PTR [rbp-0x38],rax
  669d0b:	cmp    QWORD PTR [rbp-0x38],0x0
  669d10:	je     0x669e0a
  669d16:	mov    rax,QWORD PTR [rip+0x182424b]        # 0x1e8df68 ; reloc g_SubWorldSet @ 0x210e300
  669d1d:	mov    rdi,rax
  669d20:	call   0x4d4a8a
  669d25:	mov    rdx,QWORD PTR [rbp-0x40]
  669d29:	mov    edx,DWORD PTR [rdx+0x686c]
  669d2f:	sub    eax,edx
  669d31:	cmp    eax,0x1d
  669d34:	setle  al
  669d37:	test   al,al
  669d39:	jne    0x669e0d
  669d3f:	mov    rax,QWORD PTR [rip+0x1824222]        # 0x1e8df68 ; reloc g_SubWorldSet @ 0x210e300
  669d46:	mov    rdi,rax
  669d49:	call   0x4d4a8a
  669d4e:	mov    rdx,QWORD PTR [rbp-0x40]
  669d52:	mov    DWORD PTR [rdx+0x686c],eax
  669d58:	mov    rax,QWORD PTR [rbp-0x58]
  669d5c:	mov    QWORD PTR [rbp-0x30],rax
  669d60:	mov    rax,QWORD PTR [rbp-0x30]
  669d64:	mov    ebx,DWORD PTR [rax+0x1]
  669d67:	mov    rax,QWORD PTR [rbp-0x38]
  669d6b:	mov    rdi,rax
  669d6e:	call   0x4b9eca
  669d73:	cmp    ebx,eax
  669d75:	sete   al
  669d78:	test   al,al
  669d7a:	jne    0x669e10
  669d80:	mov    rax,QWORD PTR [rbp-0x38]
  669d84:	mov    eax,DWORD PTR [rax+0x7c]
  669d87:	test   eax,eax
  669d89:	js     0x669e13
  669d8f:	mov    rax,QWORD PTR [rbp-0x38]
  669d93:	mov    eax,DWORD PTR [rax+0x74]
  669d96:	mov    DWORD PTR [rbp-0x24],eax
  669d99:	mov    rax,QWORD PTR [rbp-0x38]
  669d9d:	mov    eax,DWORD PTR [rax+0x7c]
  669da0:	mov    DWORD PTR [rbp-0x20],eax
  669da3:	mov    rax,QWORD PTR [rbp-0x30]
  669da7:	mov    ecx,DWORD PTR [rax+0x1]
  669daa:	mov    edx,DWORD PTR [rbp-0x20]
  669dad:	mov    eax,DWORD PTR [rbp-0x24]
  669db0:	mov    esi,eax
  669db2:	mov    rax,QWORD PTR [rip+0x1822c2f]        # 0x1e8c9e8 ; reloc g_GlobalFunction @ 0x210aec0
  669db9:	lea    rdi,[rax+0x3420]
  669dc0:	call   0x6417b0
  669dc5:	mov    DWORD PTR [rbp-0x1c],eax
  669dc8:	cmp    DWORD PTR [rbp-0x1c],0x0
  669dcc:	jle    0x669e16
  669dce:	mov    rax,QWORD PTR [rip+0x18246f3]        # 0x1e8e4c8 ; reloc g_GlobalVariable @ 0x1f67ea0
  669dd5:	mov    rax,QWORD PTR [rax+0x12a9e0]
  669ddc:	mov    edx,DWORD PTR [rbp-0x1c]
  669ddf:	mov    esi,edx
  669de1:	mov    rdi,rax
  669de4:	call   0x4d4f3c
  669de9:	mov    QWORD PTR [rbp-0x18],rax
  669ded:	cmp    QWORD PTR [rbp-0x18],0x0
  669df2:	je     0x669e19
  669df4:	mov    edx,DWORD PTR [rbp-0x4c]
  669df7:	mov    rax,QWORD PTR [rbp-0x18]
  669dfb:	mov    esi,edx
  669dfd:	mov    rdi,rax
  669e00:	call   0x4e08f6
  669e05:	jmp    0x669e1a
  669e07:	nop
  669e08:	jmp    0x669e1a
  669e0a:	nop
  669e0b:	jmp    0x669e1a
  669e0d:	nop
  669e0e:	jmp    0x669e1a
  669e10:	nop
  669e11:	jmp    0x669e1a
  669e13:	nop
  669e14:	jmp    0x669e1a
  669e16:	nop
  669e17:	jmp    0x669e1a
  669e19:	nop
  669e1a:	add    rsp,0x58
  669e1e:	pop    rbx
  669e1f:	leave
  669e20:	ret
  669e21:	nop


# ARCHIVE ENTRY: gs-architecture-static-20261003/evidence/network-func-669e22.asm
; EH range 0x669e22..0x669e90, symbol KProtocolProcess::C2S_InteractiveApply(int, unsigned char*, int)
  669e22:	push   rbp
  669e23:	mov    rbp,rsp
  669e26:	sub    rsp,0x30
  669e2a:	mov    QWORD PTR [rbp-0x18],rdi
  669e2e:	mov    DWORD PTR [rbp-0x1c],esi
  669e31:	mov    QWORD PTR [rbp-0x28],rdx
  669e35:	mov    DWORD PTR [rbp-0x2c],ecx
  669e38:	mov    rax,QWORD PTR [rbp-0x28]
  669e3c:	mov    QWORD PTR [rbp-0x10],rax
  669e40:	mov    rax,QWORD PTR [rip+0x1824681]        # 0x1e8e4c8 ; reloc g_GlobalVariable @ 0x1f67ea0
  669e47:	mov    rax,QWORD PTR [rax+0x12a9e0]
  669e4e:	mov    edx,DWORD PTR [rbp-0x1c]
  669e51:	mov    esi,edx
  669e53:	mov    rdi,rax
  669e56:	call   0x4d4f3c
  669e5b:	mov    QWORD PTR [rbp-0x8],rax
  669e5f:	cmp    QWORD PTR [rbp-0x8],0x0
  669e64:	je     0x669e8d
  669e66:	mov    rax,QWORD PTR [rbp-0x10]
  669e6a:	movzx  eax,BYTE PTR [rax+0x1]
  669e6e:	movsx  edx,al
  669e71:	mov    rax,QWORD PTR [rbp-0x10]
  669e75:	mov    eax,DWORD PTR [rax+0x2]
  669e78:	mov    rcx,QWORD PTR [rbp-0x8]
  669e7c:	add    rcx,0x5b20
  669e83:	mov    esi,eax
  669e85:	mov    rdi,rcx
  669e88:	call   0x510162
  669e8d:	leave
  669e8e:	ret
  669e8f:	nop


# ARCHIVE ENTRY: gs-architecture-static-20261003/evidence/network-func-669e90.asm
; EH range 0x669e90..0x669efe, symbol KProtocolProcess::C2S_InteractiveReply(int, unsigned char*, int)
  669e90:	push   rbp
  669e91:	mov    rbp,rsp
  669e94:	sub    rsp,0x30
  669e98:	mov    QWORD PTR [rbp-0x18],rdi
  669e9c:	mov    DWORD PTR [rbp-0x1c],esi
  669e9f:	mov    QWORD PTR [rbp-0x28],rdx
  669ea3:	mov    DWORD PTR [rbp-0x2c],ecx
  669ea6:	mov    rax,QWORD PTR [rbp-0x28]
  669eaa:	mov    QWORD PTR [rbp-0x10],rax
  669eae:	mov    rax,QWORD PTR [rip+0x1824613]        # 0x1e8e4c8 ; reloc g_GlobalVariable @ 0x1f67ea0
  669eb5:	mov    rax,QWORD PTR [rax+0x12a9e0]
  669ebc:	mov    edx,DWORD PTR [rbp-0x1c]
  669ebf:	mov    esi,edx
  669ec1:	mov    rdi,rax
  669ec4:	call   0x4d4f3c
  669ec9:	mov    QWORD PTR [rbp-0x8],rax
  669ecd:	cmp    QWORD PTR [rbp-0x8],0x0
  669ed2:	je     0x669efb
  669ed4:	mov    rax,QWORD PTR [rbp-0x10]
  669ed8:	movzx  eax,BYTE PTR [rax+0x1]
  669edc:	movzx  edx,al
  669edf:	mov    rax,QWORD PTR [rbp-0x10]
  669ee3:	mov    eax,DWORD PTR [rax+0x2]
  669ee6:	mov    rcx,QWORD PTR [rbp-0x8]
  669eea:	add    rcx,0x5b20
  669ef1:	mov    esi,eax
  669ef3:	mov    rdi,rcx
  669ef6:	call   0x51046e
  669efb:	leave
  669efc:	ret
  669efd:	nop


# ARCHIVE ENTRY: gs-architecture-static-20261003/evidence/network-func-669efe.asm
; EH range 0x669efe..0x669f4e, symbol KProtocolProcess::C2S_InteractiveClean(int, unsigned char*, int)
  669efe:	push   rbp
  669eff:	mov    rbp,rsp
  669f02:	sub    rsp,0x30
  669f06:	mov    QWORD PTR [rbp-0x18],rdi
  669f0a:	mov    DWORD PTR [rbp-0x1c],esi
  669f0d:	mov    QWORD PTR [rbp-0x28],rdx
  669f11:	mov    DWORD PTR [rbp-0x2c],ecx
  669f14:	mov    rax,QWORD PTR [rip+0x18245ad]        # 0x1e8e4c8 ; reloc g_GlobalVariable @ 0x1f67ea0
  669f1b:	mov    rax,QWORD PTR [rax+0x12a9e0]
  669f22:	mov    edx,DWORD PTR [rbp-0x1c]
  669f25:	mov    esi,edx
  669f27:	mov    rdi,rax
  669f2a:	call   0x4d4f3c
  669f2f:	mov    QWORD PTR [rbp-0x8],rax
  669f33:	cmp    QWORD PTR [rbp-0x8],0x0
  669f38:	je     0x669f4c
  669f3a:	mov    rax,QWORD PTR [rbp-0x8]
  669f3e:	add    rax,0x5b20
  669f44:	mov    rdi,rax
  669f47:	call   0x510db4
  669f4c:	leave
  669f4d:	ret


# ARCHIVE ENTRY: gs-architecture-static-20261003/evidence/network-func-669f4e.asm
; EH range 0x669f4e..0x669fde, symbol KProtocolProcess::C2S_SepxxxxxxItem(int, unsigned char*, int)
  669f4e:	push   rbp
  669f4f:	mov    rbp,rsp
  669f52:	push   rbx
  669f53:	sub    rsp,0x38
  669f57:	mov    QWORD PTR [rbp-0x28],rdi
  669f5b:	mov    DWORD PTR [rbp-0x2c],esi
  669f5e:	mov    QWORD PTR [rbp-0x38],rdx
  669f62:	mov    DWORD PTR [rbp-0x3c],ecx
  669f65:	mov    rax,QWORD PTR [rbp-0x38]
  669f69:	mov    QWORD PTR [rbp-0x20],rax
  669f6d:	mov    rax,QWORD PTR [rip+0x1824554]        # 0x1e8e4c8 ; reloc g_GlobalVariable @ 0x1f67ea0
  669f74:	mov    rax,QWORD PTR [rax+0x12a9e0]
  669f7b:	mov    edx,DWORD PTR [rbp-0x2c]
  669f7e:	mov    esi,edx
  669f80:	mov    rdi,rax
  669f83:	call   0x4d4f3c
  669f88:	mov    QWORD PTR [rbp-0x18],rax
  669f8c:	cmp    QWORD PTR [rbp-0x18],0x0
  669f91:	je     0x669fd7
  669f93:	mov    rax,QWORD PTR [rbp-0x20]
  669f97:	movzx  eax,WORD PTR [rax+0x4]
  669f9b:	movzx  esi,ax
  669f9e:	mov    rax,QWORD PTR [rbp-0x20]
  669fa2:	movzx  eax,BYTE PTR [rax+0x3]
  669fa6:	movzx  ecx,al
  669fa9:	mov    rax,QWORD PTR [rbp-0x20]
  669fad:	movzx  eax,BYTE PTR [rax+0x2]
  669fb1:	movzx  edx,al
  669fb4:	mov    rax,QWORD PTR [rbp-0x20]
  669fb8:	movzx  eax,BYTE PTR [rax+0x1]
  669fbc:	movzx  eax,al
  669fbf:	mov    rbx,QWORD PTR [rbp-0x18]
  669fc3:	add    rbx,0x3a8
  669fca:	mov    r8d,esi
  669fcd:	mov    esi,eax
  669fcf:	mov    rdi,rbx
  669fd2:	call   0x76ba4a
  669fd7:	add    rsp,0x38
  669fdb:	pop    rbx
  669fdc:	leave
  669fdd:	ret


# ARCHIVE ENTRY: gs-architecture-static-20261003/evidence/network-func-669fde.asm
; EH range 0x669fde..0x66a014, symbol KProtocolProcess::C2S_StallSetSellAdv(int, unsigned char*, int)
  669fde:	push   rbp
  669fdf:	mov    rbp,rsp
  669fe2:	sub    rsp,0x30
  669fe6:	mov    QWORD PTR [rbp-0x18],rdi
  669fea:	mov    DWORD PTR [rbp-0x1c],esi
  669fed:	mov    QWORD PTR [rbp-0x28],rdx
  669ff1:	mov    DWORD PTR [rbp-0x2c],ecx
  669ff4:	mov    rax,QWORD PTR [rbp-0x28]
  669ff8:	mov    QWORD PTR [rbp-0x8],rax
  669ffc:	mov    rax,QWORD PTR [rbp-0x8]
  66a000:	lea    rdx,[rax+0x1]
  66a004:	mov    eax,DWORD PTR [rbp-0x1c]
  66a007:	mov    rsi,rdx
  66a00a:	mov    edi,eax
  66a00c:	call   0xdf5a48
  66a011:	leave
  66a012:	ret
  66a013:	nop


# ARCHIVE ENTRY: gs-architecture-static-20261003/evidence/network-func-66a014.asm
; EH range 0x66a014..0x66a0b0, symbol KProtocolProcess::C2S_StallMarkPrice(int, unsigned char*, int)
  66a014:	push   rbp
  66a015:	mov    rbp,rsp
  66a018:	sub    rsp,0x70
  66a01c:	mov    QWORD PTR [rbp-0x58],rdi
  66a020:	mov    DWORD PTR [rbp-0x5c],esi
  66a023:	mov    QWORD PTR [rbp-0x68],rdx
  66a027:	mov    DWORD PTR [rbp-0x6c],ecx
  66a02a:	mov    rax,QWORD PTR [rbp-0x68]
  66a02e:	mov    QWORD PTR [rbp-0x18],rax
  66a032:	mov    rax,QWORD PTR [rbp-0x18]
  66a036:	mov    eax,DWORD PTR [rax+0x5]
  66a039:	mov    DWORD PTR [rbp-0x10],eax
  66a03c:	cmp    DWORD PTR [rbp-0x10],0x7
  66a040:	jg     0x66a0ac
  66a042:	mov    DWORD PTR [rbp-0xc],0x0
  66a049:	jmp    0x66a089
  66a04b:	mov    edx,DWORD PTR [rbp-0xc]
  66a04e:	mov    rax,QWORD PTR [rbp-0x18]
  66a052:	movsxd rdx,edx
  66a055:	mov    eax,DWORD PTR [rax+rdx*8+0x9]
  66a059:	mov    DWORD PTR [rbp-0x8],eax
  66a05c:	mov    edx,DWORD PTR [rbp-0xc]
  66a05f:	mov    rax,QWORD PTR [rbp-0x18]
  66a063:	movsxd rdx,edx
  66a066:	mov    eax,DWORD PTR [rax+rdx*8+0xd]
  66a06a:	mov    DWORD PTR [rbp-0x4],eax
  66a06d:	mov    eax,DWORD PTR [rbp-0xc]
  66a070:	cdqe
  66a072:	mov    edx,DWORD PTR [rbp-0x8]
  66a075:	mov    DWORD PTR [rbp+rax*8-0x50],edx
  66a079:	mov    eax,DWORD PTR [rbp-0xc]
  66a07c:	cdqe
  66a07e:	mov    edx,DWORD PTR [rbp-0x4]
  66a081:	mov    DWORD PTR [rbp+rax*8-0x4c],edx
  66a085:	add    DWORD PTR [rbp-0xc],0x1
  66a089:	mov    eax,DWORD PTR [rbp-0xc]
  66a08c:	cmp    eax,DWORD PTR [rbp-0x10]
  66a08f:	setl   al
  66a092:	test   al,al
  66a094:	jne    0x66a04b
  66a096:	mov    edx,DWORD PTR [rbp-0x10]
  66a099:	lea    rcx,[rbp-0x50]
  66a09d:	mov    eax,DWORD PTR [rbp-0x5c]
  66a0a0:	mov    rsi,rcx
  66a0a3:	mov    edi,eax
  66a0a5:	call   0xdf5b78
  66a0aa:	jmp    0x66a0ad
  66a0ac:	nop
  66a0ad:	leave
  66a0ae:	ret
  66a0af:	nop


# ARCHIVE ENTRY: gs-architecture-static-20261003/evidence/network-func-66a0b0.asm
; EH range 0x66a0b0..0x66a0f2, symbol KProtocolProcess::C2S_StallSetSellState(int, unsigned char*, int)
  66a0b0:	push   rbp
  66a0b1:	mov    rbp,rsp
  66a0b4:	sub    rsp,0x30
  66a0b8:	mov    QWORD PTR [rbp-0x18],rdi
  66a0bc:	mov    DWORD PTR [rbp-0x1c],esi
  66a0bf:	mov    QWORD PTR [rbp-0x28],rdx
  66a0c3:	mov    DWORD PTR [rbp-0x2c],ecx
  66a0c6:	mov    rax,QWORD PTR [rbp-0x28]
  66a0ca:	mov    QWORD PTR [rbp-0x8],rax
  66a0ce:	mov    rax,QWORD PTR [rbp-0x8]
  66a0d2:	mov    eax,DWORD PTR [rax+0x1]
  66a0d5:	test   eax,eax
  66a0d7:	je     0x66a0e5
  66a0d9:	mov    eax,DWORD PTR [rbp-0x1c]
  66a0dc:	mov    edi,eax
  66a0de:	call   0xdf5cfa
  66a0e3:	jmp    0x66a0ef
  66a0e5:	mov    eax,DWORD PTR [rbp-0x1c]
  66a0e8:	mov    edi,eax
  66a0ea:	call   0xdf6206
  66a0ef:	leave
  66a0f0:	ret
  66a0f1:	nop


# ARCHIVE ENTRY: gs-architecture-static-20261003/evidence/network-func-66a0f2.asm
; EH range 0x66a0f2..0x66a12c, symbol KProtocolProcess::C2S_StallViewStall(int, unsigned char*, int)
  66a0f2:	push   rbp
  66a0f3:	mov    rbp,rsp
  66a0f6:	sub    rsp,0x30
  66a0fa:	mov    QWORD PTR [rbp-0x18],rdi
  66a0fe:	mov    DWORD PTR [rbp-0x1c],esi
  66a101:	mov    QWORD PTR [rbp-0x28],rdx
  66a105:	mov    DWORD PTR [rbp-0x2c],ecx
  66a108:	mov    rax,QWORD PTR [rbp-0x28]
  66a10c:	mov    QWORD PTR [rbp-0x10],rax
  66a110:	mov    rax,QWORD PTR [rbp-0x10]
  66a114:	mov    eax,DWORD PTR [rax+0x1]
  66a117:	mov    DWORD PTR [rbp-0x4],eax
  66a11a:	mov    edx,DWORD PTR [rbp-0x4]
  66a11d:	mov    eax,DWORD PTR [rbp-0x1c]
  66a120:	mov    esi,edx
  66a122:	mov    edi,eax
  66a124:	call   0xdf648c
  66a129:	leave
  66a12a:	ret
  66a12b:	nop


# ARCHIVE ENTRY: gs-architecture-static-20261003/evidence/network-func-66a12c.asm
; EH range 0x66a12c..0x66a186, symbol KProtocolProcess::C2S_StallBuy(int, unsigned char*, int)
  66a12c:	push   rbp
  66a12d:	mov    rbp,rsp
  66a130:	push   rbx
  66a131:	sub    rsp,0x48
  66a135:	mov    QWORD PTR [rbp-0x38],rdi
  66a139:	mov    DWORD PTR [rbp-0x3c],esi
  66a13c:	mov    QWORD PTR [rbp-0x48],rdx
  66a140:	mov    DWORD PTR [rbp-0x4c],ecx
  66a143:	mov    rax,QWORD PTR [rbp-0x48]
  66a147:	mov    QWORD PTR [rbp-0x28],rax
  66a14b:	mov    rax,QWORD PTR [rbp-0x28]
  66a14f:	mov    eax,DWORD PTR [rax+0x1]
  66a152:	mov    DWORD PTR [rbp-0x1c],eax
  66a155:	mov    rax,QWORD PTR [rbp-0x28]
  66a159:	mov    eax,DWORD PTR [rax+0x5]
  66a15c:	mov    DWORD PTR [rbp-0x18],eax
  66a15f:	mov    rax,QWORD PTR [rbp-0x28]
  66a163:	mov    eax,DWORD PTR [rax+0x9]
  66a166:	mov    DWORD PTR [rbp-0x14],eax
  66a169:	mov    ecx,DWORD PTR [rbp-0x14]
  66a16c:	mov    edx,DWORD PTR [rbp-0x18]
  66a16f:	mov    ebx,DWORD PTR [rbp-0x1c]
  66a172:	mov    eax,DWORD PTR [rbp-0x3c]
  66a175:	mov    esi,ebx
  66a177:	mov    edi,eax
  66a179:	call   0xdf6588
  66a17e:	add    rsp,0x48
  66a182:	pop    rbx
  66a183:	leave
  66a184:	ret
  66a185:	nop


# ARCHIVE ENTRY: gs-architecture-static-20261003/evidence/network-func-66a186.asm
; EH range 0x66a186..0x66a1ea, symbol KProtocolProcess::C2S_SetMoodPhrase(int, unsigned char*, int)
  66a186:	push   rbp
  66a187:	mov    rbp,rsp
  66a18a:	sub    rsp,0x30
  66a18e:	mov    QWORD PTR [rbp-0x18],rdi
  66a192:	mov    DWORD PTR [rbp-0x1c],esi
  66a195:	mov    QWORD PTR [rbp-0x28],rdx
  66a199:	mov    DWORD PTR [rbp-0x2c],ecx
  66a19c:	mov    rax,QWORD PTR [rbp-0x28]
  66a1a0:	mov    QWORD PTR [rbp-0x10],rax
  66a1a4:	mov    rax,QWORD PTR [rip+0x182431d]        # 0x1e8e4c8 ; reloc g_GlobalVariable @ 0x1f67ea0
  66a1ab:	mov    rax,QWORD PTR [rax+0x12a9e0]
  66a1b2:	mov    edx,DWORD PTR [rbp-0x1c]
  66a1b5:	mov    esi,edx
  66a1b7:	mov    rdi,rax
  66a1ba:	call   0x4d4f3c
  66a1bf:	mov    QWORD PTR [rbp-0x8],rax
  66a1c3:	cmp    QWORD PTR [rbp-0x8],0x0
  66a1c8:	je     0x66a1e7
  66a1ca:	mov    rax,QWORD PTR [rbp-0x10]
  66a1ce:	lea    rdx,[rax+0x5]
  66a1d2:	mov    rax,QWORD PTR [rbp-0x8]
  66a1d6:	add    rax,0xc0
  66a1dc:	mov    rsi,rdx
  66a1df:	mov    rdi,rax
  66a1e2:	call   0x631172
  66a1e7:	leave
  66a1e8:	ret
  66a1e9:	nop


# ARCHIVE ENTRY: gs-architecture-static-20261003/evidence/network-func-66a1ea.asm
; EH range 0x66a1ea..0x66a230, symbol KProtocolProcess::C2S_SyncCompList(int, unsigned char*, int)
  66a1ea:	push   rbp
  66a1eb:	mov    rbp,rsp
  66a1ee:	sub    rsp,0x30
  66a1f2:	mov    QWORD PTR [rbp-0x18],rdi
  66a1f6:	mov    DWORD PTR [rbp-0x1c],esi
  66a1f9:	mov    QWORD PTR [rbp-0x28],rdx
  66a1fd:	mov    DWORD PTR [rbp-0x2c],ecx
  66a200:	mov    rax,QWORD PTR [rbp-0x28]
  66a204:	mov    QWORD PTR [rbp-0x8],rax
  66a208:	mov    rax,QWORD PTR [rbp-0x8]
  66a20c:	mov    ecx,DWORD PTR [rax+0x2]
  66a20f:	mov    rax,QWORD PTR [rbp-0x8]
  66a213:	movzx  eax,BYTE PTR [rax+0x1]
  66a217:	movzx  edx,al
  66a21a:	mov    eax,DWORD PTR [rbp-0x1c]
  66a21d:	mov    esi,eax
  66a21f:	mov    rax,QWORD PTR [rip+0x1823d42]        # 0x1e8df68 ; reloc g_SubWorldSet @ 0x210e300
  66a226:	mov    rdi,rax
  66a229:	call   0x6725e0
  66a22e:	leave
  66a22f:	ret


# ARCHIVE ENTRY: gs-architecture-static-20261003/evidence/network-func-66a230.asm
; EH range 0x66a230..0x66a264, symbol KProtocolProcess::C2S_NewTongHanlder(int, unsigned char*, int)
  66a230:	push   rbp
  66a231:	mov    rbp,rsp
  66a234:	sub    rsp,0x20
  66a238:	mov    QWORD PTR [rbp-0x8],rdi
  66a23c:	mov    DWORD PTR [rbp-0xc],esi
  66a23f:	mov    QWORD PTR [rbp-0x18],rdx
  66a243:	mov    DWORD PTR [rbp-0x1c],ecx
  66a246:	mov    ecx,DWORD PTR [rbp-0x1c]
  66a249:	mov    rdx,QWORD PTR [rbp-0x18]
  66a24d:	mov    eax,DWORD PTR [rbp-0xc]
  66a250:	mov    esi,eax
  66a252:	mov    rax,QWORD PTR [rip+0x181f3bf]        # 0x1e89618 ; reloc g_clsTongProcess @ 0x2cb2180
  66a259:	mov    rdi,rax
  66a25c:	call   0x82f906
  66a261:	leave
  66a262:	ret
  66a263:	nop


# ARCHIVE ENTRY: gs-architecture-static-20261003/evidence/network-func-66a264.asm
; EH range 0x66a264..0x66a298, symbol KProtocolProcess::C2S_WantedBossHandler(int, unsigned char*, int)
  66a264:	push   rbp
  66a265:	mov    rbp,rsp
  66a268:	sub    rsp,0x20
  66a26c:	mov    QWORD PTR [rbp-0x8],rdi
  66a270:	mov    DWORD PTR [rbp-0xc],esi
  66a273:	mov    QWORD PTR [rbp-0x18],rdx
  66a277:	mov    DWORD PTR [rbp-0x1c],ecx
  66a27a:	mov    ecx,DWORD PTR [rbp-0x1c]
  66a27d:	mov    rdx,QWORD PTR [rbp-0x18]
  66a281:	mov    eax,DWORD PTR [rbp-0xc]
  66a284:	mov    esi,eax
  66a286:	mov    rax,QWORD PTR [rip+0x1822cb3]        # 0x1e8cf40 ; reloc g_wantedBossMgr @ 0x4404ec0
  66a28d:	mov    rdi,rax
  66a290:	call   0xde8a5c
  66a295:	leave
  66a296:	ret
  66a297:	nop


# ARCHIVE ENTRY: gs-architecture-static-20261003/evidence/network-func-66a298.asm
; EH range 0x66a298..0x66a328, symbol KProtocolProcess::C2S_GamePlugAnti(int, unsigned char*, int)
  66a298:	push   rbp
  66a299:	mov    rbp,rsp
  66a29c:	push   rbx
  66a29d:	sub    rsp,0x38
  66a2a1:	mov    QWORD PTR [rbp-0x28],rdi
  66a2a5:	mov    DWORD PTR [rbp-0x2c],esi
  66a2a8:	mov    QWORD PTR [rbp-0x38],rdx
  66a2ac:	mov    DWORD PTR [rbp-0x3c],ecx
  66a2af:	mov    rax,QWORD PTR [rip+0x1824212]        # 0x1e8e4c8 ; reloc g_GlobalVariable @ 0x1f67ea0
  66a2b6:	mov    rax,QWORD PTR [rax+0x12a9e0]
  66a2bd:	mov    edx,DWORD PTR [rbp-0x2c]
  66a2c0:	mov    esi,edx
  66a2c2:	mov    rdi,rax
  66a2c5:	call   0x4d4f3c
  66a2ca:	mov    QWORD PTR [rbp-0x20],rax
  66a2ce:	cmp    QWORD PTR [rbp-0x20],0x0
  66a2d3:	je     0x66a31f
  66a2d5:	mov    rax,QWORD PTR [rbp-0x38]
  66a2d9:	mov    QWORD PTR [rbp-0x18],rax
  66a2dd:	mov    rax,QWORD PTR [rbp-0x18]
  66a2e1:	mov    eax,DWORD PTR [rax+0x4]
  66a2e4:	movzx  edx,ax
  66a2e7:	mov    rax,QWORD PTR [rbp-0x18]
  66a2eb:	mov    eax,DWORD PTR [rax+0x4]
  66a2ee:	shr    eax,0x10
  66a2f1:	movzx  eax,ax
  66a2f4:	mov    esi,eax
  66a2f6:	and    esi,0xf
  66a2f9:	mov    rax,QWORD PTR [rbp-0x18]
  66a2fd:	mov    eax,DWORD PTR [rax+0x4]
  66a300:	shr    eax,0x14
  66a303:	movzx  eax,ax
  66a306:	mov    ebx,eax
  66a308:	and    ebx,0xf
  66a30b:	mov    rax,QWORD PTR [rbp-0x20]
  66a30f:	mov    ecx,edx
  66a311:	mov    edx,esi
  66a313:	mov    esi,ebx
  66a315:	mov    rdi,rax
  66a318:	call   0x4e694c
  66a31d:	jmp    0x66a320
  66a31f:	nop
  66a320:	add    rsp,0x38
  66a324:	pop    rbx
  66a325:	leave
  66a326:	ret
  66a327:	nop


# ARCHIVE ENTRY: gs-architecture-static-20261003/evidence/network-func-66a328.asm
; EH range 0x66a328..0x66a3c6, symbol KProtocolProcess::C2S_LingShiCompose(int, unsigned char*, int)
  66a328:	push   rbp
  66a329:	mov    rbp,rsp
  66a32c:	sub    rsp,0x40
  66a330:	mov    QWORD PTR [rbp-0x28],rdi
  66a334:	mov    DWORD PTR [rbp-0x2c],esi
  66a337:	mov    QWORD PTR [rbp-0x38],rdx
  66a33b:	mov    DWORD PTR [rbp-0x3c],ecx
  66a33e:	mov    rax,QWORD PTR [rip+0x1824183]        # 0x1e8e4c8 ; reloc g_GlobalVariable @ 0x1f67ea0
  66a345:	mov    rax,QWORD PTR [rax+0x12a9e0]
  66a34c:	mov    edx,DWORD PTR [rbp-0x2c]
  66a34f:	mov    esi,edx
  66a351:	mov    rdi,rax
  66a354:	call   0x4d4f3c
  66a359:	mov    QWORD PTR [rbp-0x18],rax
  66a35d:	cmp    QWORD PTR [rbp-0x18],0x0
  66a362:	je     0x66a3c4
  66a364:	mov    rax,QWORD PTR [rip+0x182415d]        # 0x1e8e4c8 ; reloc g_GlobalVariable @ 0x1f67ea0
  66a36b:	mov    edx,DWORD PTR [rax+0x1c]
  66a36e:	mov    rax,QWORD PTR [rbp-0x18]
  66a372:	mov    eax,DWORD PTR [rax+0x871a4]
  66a378:	mov    ecx,edx
  66a37a:	sub    ecx,eax
  66a37c:	mov    eax,ecx
  66a37e:	mov    DWORD PTR [rbp-0xc],eax
  66a381:	cmp    DWORD PTR [rbp-0xc],0x2c
  66a385:	jle    0x66a3b6
  66a387:	cmp    DWORD PTR [rbp-0xc],0x87
  66a38e:	jg     0x66a3b6
  66a390:	mov    rax,QWORD PTR [rbp-0x38]
  66a394:	mov    QWORD PTR [rbp-0x8],rax
  66a398:	mov    rdx,QWORD PTR [rbp-0x8]
  66a39c:	mov    rax,QWORD PTR [rbp-0x18]
  66a3a0:	mov    rsi,rax
  66a3a3:	mov    rax,QWORD PTR [rip+0x182411e]        # 0x1e8e4c8 ; reloc g_GlobalVariable @ 0x1f67ea0
  66a3aa:	lea    rdi,[rax+0x12e728]
  66a3b1:	call   0x9f3d2a
  66a3b6:	mov    rax,QWORD PTR [rbp-0x18]
  66a3ba:	mov    DWORD PTR [rax+0x871a4],0x0
  66a3c4:	leave
  66a3c5:	ret


# ARCHIVE ENTRY: gs-architecture-static-20261003/evidence/network-func-66a3c6.asm
; EH range 0x66a3c6..0x66a434, symbol KProtocolProcess::C2S_RandomTaskCallBack(int, unsigned char*, int)
  66a3c6:	push   rbp
  66a3c7:	mov    rbp,rsp
  66a3ca:	sub    rsp,0x40
  66a3ce:	mov    QWORD PTR [rbp-0x28],rdi
  66a3d2:	mov    DWORD PTR [rbp-0x2c],esi
  66a3d5:	mov    QWORD PTR [rbp-0x38],rdx
  66a3d9:	mov    DWORD PTR [rbp-0x3c],ecx
  66a3dc:	mov    rax,QWORD PTR [rip+0x18240e5]        # 0x1e8e4c8 ; reloc g_GlobalVariable @ 0x1f67ea0
  66a3e3:	mov    rax,QWORD PTR [rax+0x12a9e0]
  66a3ea:	mov    edx,DWORD PTR [rbp-0x2c]
  66a3ed:	mov    esi,edx
  66a3ef:	mov    rdi,rax
  66a3f2:	call   0x4d4f3c
  66a3f7:	mov    QWORD PTR [rbp-0x18],rax
  66a3fb:	cmp    QWORD PTR [rbp-0x18],0x0
  66a400:	je     0x66a431
  66a402:	mov    rax,QWORD PTR [rbp-0x18]
  66a406:	add    rax,0x872b0
  66a40c:	mov    QWORD PTR [rbp-0x10],rax
  66a410:	mov    rax,QWORD PTR [rbp-0x38]
  66a414:	mov    QWORD PTR [rbp-0x8],rax
  66a418:	mov    rax,QWORD PTR [rbp-0x8]
  66a41c:	mov    ecx,DWORD PTR [rax+0x1]
  66a41f:	mov    rdx,QWORD PTR [rbp-0x18]
  66a423:	mov    rax,QWORD PTR [rbp-0x10]
  66a427:	mov    esi,ecx
  66a429:	mov    rdi,rax
  66a42c:	call   0x4e4506
  66a431:	leave
  66a432:	ret
  66a433:	nop


# ARCHIVE ENTRY: gs-architecture-static-20261003/evidence/network-func-66a434.asm
; EH range 0x66a434..0x66a4b0, symbol KProtocolProcess::C2S_DynChannelMsg(int, unsigned char*, int)
  66a434:	push   rbp
  66a435:	mov    rbp,rsp
  66a438:	push   r12
  66a43a:	push   rbx
  66a43b:	sub    rsp,0x30
  66a43f:	mov    QWORD PTR [rbp-0x28],rdi
  66a443:	mov    DWORD PTR [rbp-0x2c],esi
  66a446:	mov    QWORD PTR [rbp-0x38],rdx
  66a44a:	mov    DWORD PTR [rbp-0x3c],ecx
  66a44d:	mov    eax,DWORD PTR [rbp-0x3c]
  66a450:	movsxd rbx,eax
  66a453:	mov    edx,DWORD PTR [rbp-0x2c]
  66a456:	lea    rax,[rbp-0x20]
  66a45a:	mov    esi,edx
  66a45c:	mov    rdi,rax
  66a45f:	call   0x87ee10
  66a464:	mov    rcx,QWORD PTR [rbp-0x38]
  66a468:	lea    rax,[rbp-0x20]
  66a46c:	mov    rdx,rbx
  66a46f:	mov    rsi,rcx
  66a472:	mov    rdi,rax
  66a475:	call   0x87ee30
  66a47a:	jmp    0x66a49b
  66a47c:	mov    ebx,edx
  66a47e:	mov    r12,rax
  66a481:	lea    rax,[rbp-0x20]
  66a485:	mov    rdi,rax
  66a488:	call   0x87ee26
  66a48d:	mov    rax,r12
  66a490:	movsxd rdx,ebx
  66a493:	mov    rdi,rax
  66a496:	call   0x44b828
  66a49b:	lea    rax,[rbp-0x20]
  66a49f:	mov    rdi,rax
  66a4a2:	call   0x87ee26
  66a4a7:	add    rsp,0x30
  66a4ab:	pop    rbx
  66a4ac:	pop    r12
  66a4ae:	leave
  66a4af:	ret


# ARCHIVE ENTRY: gs-architecture-static-20261003/evidence/network-func-66a4b0.asm
; EH range 0x66a4b0..0x66a552, symbol KProtocolProcess::C2S_CommonInputString(int, unsigned char*, int)
  66a4b0:	push   rbp
  66a4b1:	mov    rbp,rsp
  66a4b4:	push   rbx
  66a4b5:	sub    rsp,0x38
  66a4b9:	mov    QWORD PTR [rbp-0x28],rdi
  66a4bd:	mov    DWORD PTR [rbp-0x2c],esi
  66a4c0:	mov    QWORD PTR [rbp-0x38],rdx
  66a4c4:	mov    DWORD PTR [rbp-0x3c],ecx
  66a4c7:	mov    rax,QWORD PTR [rbp-0x38]
  66a4cb:	mov    QWORD PTR [rbp-0x20],rax
  66a4cf:	cmp    DWORD PTR [rbp-0x2c],0x0
  66a4d3:	jle    0x66a544
  66a4d5:	cmp    DWORD PTR [rbp-0x2c],0x707
  66a4dc:	jg     0x66a547
  66a4de:	mov    rax,QWORD PTR [rip+0x1823fe3]        # 0x1e8e4c8 ; reloc g_GlobalVariable @ 0x1f67ea0
  66a4e5:	mov    rax,QWORD PTR [rax+0x12a9e0]
  66a4ec:	mov    edx,DWORD PTR [rbp-0x2c]
  66a4ef:	mov    esi,edx
  66a4f1:	mov    rdi,rax
  66a4f4:	call   0x4d4f3c
  66a4f9:	mov    QWORD PTR [rbp-0x18],rax
  66a4fd:	mov    rax,QWORD PTR [rbp-0x18]
  66a501:	mov    eax,DWORD PTR [rax+0x178]
  66a507:	test   eax,eax
  66a509:	je     0x66a54a
  66a50b:	mov    rax,QWORD PTR [rbp-0x20]
  66a50f:	lea    rcx,[rax+0xb]
  66a513:	mov    rax,QWORD PTR [rbp-0x20]
  66a517:	mov    edx,DWORD PTR [rax+0x5]
  66a51a:	mov    rax,QWORD PTR [rbp-0x18]
  66a51e:	lea    rbx,[rax+0x875a8]
  66a525:	mov    eax,DWORD PTR [rbp-0x2c]
  66a528:	mov    r9d,0x0
  66a52e:	mov    r8,rcx
  66a531:	mov    ecx,edx
  66a533:	mov    edx,eax
  66a535:	mov    esi,0x0
  66a53a:	mov    rdi,rbx
  66a53d:	call   0xa70024
  66a542:	jmp    0x66a54b
  66a544:	nop
  66a545:	jmp    0x66a54b
  66a547:	nop
  66a548:	jmp    0x66a54b
  66a54a:	nop
  66a54b:	add    rsp,0x38
  66a54f:	pop    rbx
  66a550:	leave
  66a551:	ret


# ARCHIVE ENTRY: gs-architecture-static-20261003/evidence/network-func-66a552.asm
; EH range 0x66a552..0x66a5f4, symbol KProtocolProcess::C2S_CommonInputNumber(int, unsigned char*, int)
  66a552:	push   rbp
  66a553:	mov    rbp,rsp
  66a556:	push   rbx
  66a557:	sub    rsp,0x38
  66a55b:	mov    QWORD PTR [rbp-0x28],rdi
  66a55f:	mov    DWORD PTR [rbp-0x2c],esi
  66a562:	mov    QWORD PTR [rbp-0x38],rdx
  66a566:	mov    DWORD PTR [rbp-0x3c],ecx
  66a569:	mov    rax,QWORD PTR [rbp-0x38]
  66a56d:	mov    QWORD PTR [rbp-0x20],rax
  66a571:	cmp    DWORD PTR [rbp-0x2c],0x0
  66a575:	jle    0x66a5e5
  66a577:	cmp    DWORD PTR [rbp-0x2c],0x707
  66a57e:	jg     0x66a5e8
  66a580:	mov    rax,QWORD PTR [rip+0x1823f41]        # 0x1e8e4c8 ; reloc g_GlobalVariable @ 0x1f67ea0
  66a587:	mov    rax,QWORD PTR [rax+0x12a9e0]
  66a58e:	mov    edx,DWORD PTR [rbp-0x2c]
  66a591:	mov    esi,edx
  66a593:	mov    rdi,rax
  66a596:	call   0x4d4f3c
  66a59b:	mov    QWORD PTR [rbp-0x18],rax
  66a59f:	mov    rax,QWORD PTR [rbp-0x18]
  66a5a3:	mov    eax,DWORD PTR [rax+0x178]
  66a5a9:	test   eax,eax
  66a5ab:	je     0x66a5eb
  66a5ad:	mov    rax,QWORD PTR [rbp-0x20]
  66a5b1:	mov    ecx,DWORD PTR [rax+0x5]
  66a5b4:	mov    rax,QWORD PTR [rbp-0x20]
  66a5b8:	mov    edx,DWORD PTR [rax+0x1]
  66a5bb:	mov    rax,QWORD PTR [rbp-0x18]
  66a5bf:	lea    rbx,[rax+0x875a8]
  66a5c6:	mov    eax,DWORD PTR [rbp-0x2c]
  66a5c9:	mov    r9d,ecx
  66a5cc:	mov    r8d,0x0
  66a5d2:	mov    ecx,edx
  66a5d4:	mov    edx,eax
  66a5d6:	mov    esi,0x0
  66a5db:	mov    rdi,rbx
  66a5de:	call   0xa70024
  66a5e3:	jmp    0x66a5ec
  66a5e5:	nop
  66a5e6:	jmp    0x66a5ec
  66a5e8:	nop
  66a5e9:	jmp    0x66a5ec
  66a5eb:	nop
  66a5ec:	add    rsp,0x38
  66a5f0:	pop    rbx
  66a5f1:	leave
  66a5f2:	ret
  66a5f3:	nop


# ARCHIVE ENTRY: gs-architecture-static-20261003/evidence/network-func-66a5f4.asm
; EH range 0x66a5f4..0x66a6ee, symbol KProtocolProcess::C2S_RollAItem(int, unsigned char*, int)
  66a5f4:	push   rbp
  66a5f5:	mov    rbp,rsp
  66a5f8:	push   r12
  66a5fa:	push   rbx
  66a5fb:	sub    rsp,0x40
  66a5ff:	mov    QWORD PTR [rbp-0x38],rdi
  66a603:	mov    DWORD PTR [rbp-0x3c],esi
  66a606:	mov    QWORD PTR [rbp-0x48],rdx
  66a60a:	mov    DWORD PTR [rbp-0x4c],ecx
  66a60d:	cmp    DWORD PTR [rbp-0x3c],0x0
  66a611:	jle    0x66a6d7
  66a617:	cmp    DWORD PTR [rbp-0x3c],0x707
  66a61e:	jg     0x66a6da
  66a624:	mov    rax,QWORD PTR [rbp-0x48]
  66a628:	mov    QWORD PTR [rbp-0x30],rax
  66a62c:	mov    rax,QWORD PTR [rbp-0x30]
  66a630:	mov    eax,DWORD PTR [rax+0x2]
  66a633:	mov    DWORD PTR [rbp-0x28],eax
  66a636:	mov    rax,QWORD PTR [rbp-0x30]
  66a63a:	mov    eax,DWORD PTR [rax+0x6]
  66a63d:	mov    DWORD PTR [rbp-0x24],eax
  66a640:	mov    eax,DWORD PTR [rbp-0x28]
  66a643:	mov    esi,eax
  66a645:	mov    rax,QWORD PTR [rip+0x1823e7c]        # 0x1e8e4c8 ; reloc g_GlobalVariable @ 0x1f67ea0
  66a64c:	lea    rdi,[rax+0x172d48]
  66a653:	call   0xa1a7e0
  66a658:	mov    QWORD PTR [rbp-0x20],rax
  66a65c:	cmp    QWORD PTR [rbp-0x20],0x0
  66a661:	je     0x66a6dd
  66a663:	mov    rax,QWORD PTR [rbp-0x20]
  66a667:	mov    rdi,rax
  66a66a:	call   0x672592
  66a66f:	cmp    eax,DWORD PTR [rbp-0x24]
  66a672:	setne  al
  66a675:	test   al,al
  66a677:	jne    0x66a6e0
  66a679:	mov    rax,QWORD PTR [rip+0x1823e48]        # 0x1e8e4c8 ; reloc g_GlobalVariable @ 0x1f67ea0
  66a680:	mov    rax,QWORD PTR [rax+0x12a9e0]
  66a687:	mov    edx,DWORD PTR [rbp-0x3c]
  66a68a:	mov    esi,edx
  66a68c:	mov    rdi,rax
  66a68f:	call   0x4d4f3c
  66a694:	mov    QWORD PTR [rbp-0x18],rax
  66a698:	cmp    QWORD PTR [rbp-0x18],0x0
  66a69d:	je     0x66a6e3
  66a69f:	mov    rax,QWORD PTR [rbp-0x20]
  66a6a3:	mov    rax,QWORD PTR [rax]
  66a6a6:	add    rax,0x10
  66a6aa:	mov    rbx,QWORD PTR [rax]
  66a6ad:	mov    rax,QWORD PTR [rbp-0x30]
  66a6b1:	movzx  eax,BYTE PTR [rax+0x1]
  66a6b5:	movzx  r12d,al
  66a6b9:	mov    rax,QWORD PTR [rbp-0x18]
  66a6bd:	mov    rdi,rax
  66a6c0:	call   0x4b9eca
  66a6c5:	mov    ecx,eax
  66a6c7:	mov    rax,QWORD PTR [rbp-0x20]
  66a6cb:	mov    edx,r12d
  66a6ce:	mov    esi,ecx
  66a6d0:	mov    rdi,rax
  66a6d3:	call   rbx
  66a6d5:	jmp    0x66a6e4
  66a6d7:	nop
  66a6d8:	jmp    0x66a6e4
  66a6da:	nop
  66a6db:	jmp    0x66a6e4
  66a6dd:	nop
  66a6de:	jmp    0x66a6e4
  66a6e0:	nop
  66a6e1:	jmp    0x66a6e4
  66a6e3:	nop
  66a6e4:	add    rsp,0x40
  66a6e8:	pop    rbx
  66a6e9:	pop    r12
  66a6eb:	leave
  66a6ec:	ret
  66a6ed:	nop


# ARCHIVE ENTRY: gs-architecture-static-20261003/evidence/network-func-66a6ee.asm
; EH range 0x66a6ee..0x66aaa6, symbol KProtocolProcess::C2S_CountDownChoice(int, unsigned char*, int)
  66a6ee:	push   rbp
  66a6ef:	mov    rbp,rsp
  66a6f2:	sub    rsp,0x110
  66a6f9:	mov    QWORD PTR [rbp-0xe8],rdi
  66a700:	mov    DWORD PTR [rbp-0xec],esi
  66a706:	mov    QWORD PTR [rbp-0xf8],rdx
  66a70d:	mov    DWORD PTR [rbp-0xfc],ecx
  66a713:	cmp    DWORD PTR [rbp-0xec],0x0
  66a71a:	jle    0x66aa94
  66a720:	cmp    DWORD PTR [rbp-0xec],0x707
  66a72a:	jg     0x66aa97
  66a730:	mov    rax,QWORD PTR [rip+0x1823d91]        # 0x1e8e4c8 ; reloc g_GlobalVariable @ 0x1f67ea0
  66a737:	mov    rax,QWORD PTR [rax+0x12a9e0]
  66a73e:	mov    edx,DWORD PTR [rbp-0xec]
  66a744:	mov    esi,edx
  66a746:	mov    rdi,rax
  66a749:	call   0x4d4f3c
  66a74e:	mov    QWORD PTR [rbp-0x48],rax
  66a752:	cmp    QWORD PTR [rbp-0x48],0x0
  66a757:	je     0x66aa9a
  66a75d:	mov    rax,QWORD PTR [rbp-0xf8]
  66a764:	mov    QWORD PTR [rbp-0x40],rax
  66a768:	lea    rdx,[rbp-0x60]
  66a76c:	mov    rax,QWORD PTR [rbp-0x40]
  66a770:	mov    eax,DWORD PTR [rax+0x2]
  66a773:	mov    ecx,0x18
  66a778:	mov    esi,eax
  66a77a:	mov    rax,QWORD PTR [rip+0x181f80f]        # 0x1e89f90 ; reloc g_CountDownAffair @ 0x34f4880
  66a781:	mov    rdi,rax
  66a784:	call   0x9ba8ec
  66a789:	mov    DWORD PTR [rbp-0x38],eax
  66a78c:	cmp    DWORD PTR [rbp-0x38],0x0
  66a790:	je     0x66aa9d
  66a796:	movzx  eax,BYTE PTR [rbp-0x60]
  66a79a:	movzx  eax,al
  66a79d:	test   eax,eax
  66a79f:	je     0x66a7af
  66a7a1:	cmp    eax,0x1
  66a7a4:	je     0x66a920
  66a7aa:	jmp    0x66aaa4
  66a7af:	lea    rax,[rbp-0xe0]
  66a7b6:	mov    rdi,rax
  66a7b9:	call   0x672626
  66a7be:	lea    rdx,[rbp-0xe0]
  66a7c5:	mov    rax,QWORD PTR [rbp-0x40]
  66a7c9:	mov    eax,DWORD PTR [rax+0x2]
  66a7cc:	mov    ecx,0x68
  66a7d1:	mov    esi,eax
  66a7d3:	mov    rax,QWORD PTR [rip+0x181f7b6]        # 0x1e89f90 ; reloc g_CountDownAffair @ 0x34f4880
  66a7da:	mov    rdi,rax
  66a7dd:	call   0x9ba8ec
  66a7e2:	mov    rax,QWORD PTR [rbp-0x48]
  66a7e6:	mov    rdi,rax
  66a7e9:	call   0x4b9eca
  66a7ee:	mov    edx,DWORD PTR [rbp-0xc0]
  66a7f4:	cmp    eax,edx
  66a7f6:	setne  al
  66a7f9:	test   al,al
  66a7fb:	jne    0x66aaa0
  66a801:	mov    rax,QWORD PTR [rbp-0x40]
  66a805:	mov    eax,DWORD PTR [rax+0x2]
  66a808:	mov    esi,eax
  66a80a:	mov    rax,QWORD PTR [rip+0x181f77f]        # 0x1e89f90 ; reloc g_CountDownAffair @ 0x34f4880
  66a811:	mov    rdi,rax
  66a814:	call   0x9ba9f6
  66a819:	mov    DWORD PTR [rbp-0x34],0x1
  66a820:	mov    edx,DWORD PTR [rbp-0xc8]
  66a826:	mov    rax,QWORD PTR [rip+0x1823c9b]        # 0x1e8e4c8 ; reloc g_GlobalVariable @ 0x1f67ea0
  66a82d:	mov    rax,QWORD PTR [rax+0x12a9e0]
  66a834:	mov    esi,edx
  66a836:	mov    rdi,rax
  66a839:	call   0x4d4f3c
  66a83e:	mov    QWORD PTR [rbp-0x30],rax
  66a842:	cmp    QWORD PTR [rbp-0x30],0x0
  66a847:	jne    0x66a852
  66a849:	mov    DWORD PTR [rbp-0x34],0x0
  66a850:	jmp    0x66a874
  66a852:	mov    rax,QWORD PTR [rbp-0x30]
  66a856:	mov    rdi,rax
  66a859:	call   0x4b9eca
  66a85e:	mov    edx,DWORD PTR [rbp-0xc4]
  66a864:	cmp    eax,edx
  66a866:	setne  al
  66a869:	test   al,al
  66a86b:	je     0x66a874
  66a86d:	mov    DWORD PTR [rbp-0x34],0x0
  66a874:	lea    rax,[rbp-0xe0]
  66a87b:	add    rax,0x24
  66a87f:	mov    rdi,rax
  66a882:	call   0xf5680b
  66a887:	mov    DWORD PTR [rbp-0x28],eax
  66a88a:	mov    DWORD PTR [rbp-0x24],0x0
  66a891:	cmp    DWORD PTR [rbp-0x34],0x0
  66a895:	je     0x66a8a0
  66a897:	mov    eax,DWORD PTR [rbp-0xc8]
  66a89d:	mov    DWORD PTR [rbp-0x24],eax
  66a8a0:	mov    rax,QWORD PTR [rbp-0x40]
  66a8a4:	movzx  eax,BYTE PTR [rax+0x1]
  66a8a8:	movzx  eax,al
  66a8ab:	mov    DWORD PTR [rbp-0x20],eax
  66a8ae:	lea    rax,[rbp-0x68]
  66a8b2:	mov    rdi,rax
  66a8b5:	call   0x44b9d8
  66a8ba:	mov    rdx,QWORD PTR [rbp-0x68]
  66a8be:	mov    rax,QWORD PTR [rbp-0xd8]
  66a8c5:	sub    rdx,rax
  66a8c8:	mov    eax,DWORD PTR [rbp-0xd0]
  66a8ce:	cdqe
  66a8d0:	cmp    rdx,rax
  66a8d3:	jle    0x66a8dc
  66a8d5:	mov    DWORD PTR [rbp-0x20],0x0
  66a8dc:	mov    rax,QWORD PTR [rbp-0x48]
  66a8e0:	mov    edx,DWORD PTR [rbp-0x28]
  66a8e3:	mov    ecx,DWORD PTR [rbp-0x20]
  66a8e6:	mov    DWORD PTR [rsp+0x8],ecx
  66a8ea:	mov    ecx,DWORD PTR [rbp-0x24]
  66a8ed:	mov    DWORD PTR [rsp],ecx
  66a8f0:	lea    r9,[rip+0xd4004a]        # 0x13aa941 ; 'dd'
  66a8f7:	mov    r8d,0x0
  66a8fd:	lea    rcx,[rip+0xd40a8c]        # 0x13ab390 ; 'OnWant'
  66a904:	mov    rsi,rax
  66a907:	mov    rax,QWORD PTR [rip+0x18220da]        # 0x1e8c9e8 ; reloc g_GlobalFunction @ 0x210aec0
  66a90e:	mov    rdi,rax
  66a911:	mov    eax,0x0
  66a916:	call   0x4b223a
  66a91b:	jmp    0x66aaa4
  66a920:	lea    rax,[rbp-0xe0]
  66a927:	mov    rdi,rax
  66a92a:	call   0x672626
  66a92f:	lea    rdx,[rbp-0xe0]
  66a936:	mov    rax,QWORD PTR [rbp-0x40]
  66a93a:	mov    eax,DWORD PTR [rax+0x2]
  66a93d:	mov    ecx,0x68
  66a942:	mov    esi,eax
  66a944:	mov    rax,QWORD PTR [rip+0x181f645]        # 0x1e89f90 ; reloc g_CountDownAffair @ 0x34f4880
  66a94b:	mov    rdi,rax
  66a94e:	call   0x9ba8ec
  66a953:	mov    rax,QWORD PTR [rbp-0x48]
  66a957:	mov    rdi,rax
  66a95a:	call   0x4b9eca
  66a95f:	mov    edx,DWORD PTR [rbp-0xc0]
  66a965:	cmp    eax,edx
  66a967:	setne  al
  66a96a:	test   al,al
  66a96c:	jne    0x66aaa3
  66a972:	mov    rax,QWORD PTR [rbp-0x40]
  66a976:	mov    eax,DWORD PTR [rax+0x2]
  66a979:	mov    esi,eax
  66a97b:	mov    rax,QWORD PTR [rip+0x181f60e]        # 0x1e89f90 ; reloc g_CountDownAffair @ 0x34f4880
  66a982:	mov    rdi,rax
  66a985:	call   0x9ba9f6
  66a98a:	mov    DWORD PTR [rbp-0x1c],0x1
  66a991:	mov    edx,DWORD PTR [rbp-0xc8]
  66a997:	mov    rax,QWORD PTR [rip+0x1823b2a]        # 0x1e8e4c8 ; reloc g_GlobalVariable @ 0x1f67ea0
  66a99e:	mov    rax,QWORD PTR [rax+0x12a9e0]
  66a9a5:	mov    esi,edx
  66a9a7:	mov    rdi,rax
  66a9aa:	call   0x4d4f3c
  66a9af:	mov    QWORD PTR [rbp-0x18],rax
  66a9b3:	cmp    QWORD PTR [rbp-0x18],0x0
  66a9b8:	jne    0x66a9c3
  66a9ba:	mov    DWORD PTR [rbp-0x1c],0x0
  66a9c1:	jmp    0x66a9e5
  66a9c3:	mov    rax,QWORD PTR [rbp-0x18]
  66a9c7:	mov    rdi,rax
  66a9ca:	call   0x4b9eca
  66a9cf:	mov    edx,DWORD PTR [rbp-0xc4]
  66a9d5:	cmp    eax,edx
  66a9d7:	setne  al
  66a9da:	test   al,al
  66a9dc:	je     0x66a9e5
  66a9de:	mov    DWORD PTR [rbp-0x1c],0x0
  66a9e5:	lea    rax,[rbp-0xe0]
  66a9ec:	add    rax,0x24
  66a9f0:	mov    rdi,rax
  66a9f3:	call   0xf5680b
  66a9f8:	mov    DWORD PTR [rbp-0xc],eax
  66a9fb:	mov    DWORD PTR [rbp-0x8],0x0
  66aa02:	cmp    DWORD PTR [rbp-0x1c],0x0
  66aa06:	je     0x66aa11
  66aa08:	mov    eax,DWORD PTR [rbp-0xc8]
  66aa0e:	mov    DWORD PTR [rbp-0x8],eax
  66aa11:	mov    rax,QWORD PTR [rbp-0x40]
  66aa15:	movzx  eax,BYTE PTR [rax+0x1]
  66aa19:	movzx  eax,al
  66aa1c:	mov    DWORD PTR [rbp-0x4],eax
  66aa1f:	lea    rax,[rbp-0x70]
  66aa23:	mov    rdi,rax
  66aa26:	call   0x44b9d8
  66aa2b:	mov    rdx,QWORD PTR [rbp-0x70]
  66aa2f:	mov    rax,QWORD PTR [rbp-0xd8]
  66aa36:	sub    rdx,rax
  66aa39:	mov    eax,DWORD PTR [rbp-0xd0]
  66aa3f:	cdqe
  66aa41:	cmp    rdx,rax
  66aa44:	jle    0x66aa53
  66aa46:	cmp    DWORD PTR [rbp-0x1c],0x0
  66aa4a:	je     0x66aa53
  66aa4c:	mov    DWORD PTR [rbp-0x4],0x0
  66aa53:	mov    rax,QWORD PTR [rbp-0x48]
  66aa57:	mov    edx,DWORD PTR [rbp-0xc]
  66aa5a:	mov    ecx,DWORD PTR [rbp-0x4]
  66aa5d:	mov    DWORD PTR [rsp+0x8],ecx
  66aa61:	mov    ecx,DWORD PTR [rbp-0x8]
  66aa64:	mov    DWORD PTR [rsp],ecx
  66aa67:	lea    r9,[rip+0xd3fed3]        # 0x13aa941 ; 'dd'
  66aa6e:	mov    r8d,0x0
  66aa74:	lea    rcx,[rip+0xd4091c]        # 0x13ab397 ; 'OnAccept'
  66aa7b:	mov    rsi,rax
  66aa7e:	mov    rax,QWORD PTR [rip+0x1821f63]        # 0x1e8c9e8 ; reloc g_GlobalFunction @ 0x210aec0
  66aa85:	mov    rdi,rax
  66aa88:	mov    eax,0x0
  66aa8d:	call   0x4b223a
  66aa92:	jmp    0x66aaa4
  66aa94:	nop
  66aa95:	jmp    0x66aaa4
  66aa97:	nop
  66aa98:	jmp    0x66aaa4
  66aa9a:	nop
  66aa9b:	jmp    0x66aaa4
  66aa9d:	nop
  66aa9e:	jmp    0x66aaa4
  66aaa0:	nop
  66aaa1:	jmp    0x66aaa4
  66aaa3:	nop
  66aaa4:	leave
  66aaa5:	ret


# ARCHIVE ENTRY: gs-architecture-static-20261003/evidence/network-func-66aaa6.asm
; EH range 0x66aaa6..0x66ad3c, symbol KProtocolProcess::C2S_ItemLockOp(int, unsigned char*, int)
  66aaa6:	push   rbp
  66aaa7:	mov    rbp,rsp
  66aaaa:	push   rbx
  66aaab:	sub    rsp,0x58
  66aaaf:	mov    QWORD PTR [rbp-0x48],rdi
  66aab3:	mov    DWORD PTR [rbp-0x4c],esi
  66aab6:	mov    QWORD PTR [rbp-0x58],rdx
  66aaba:	mov    DWORD PTR [rbp-0x5c],ecx
  66aabd:	cmp    DWORD PTR [rbp-0x4c],0x0
  66aac1:	jle    0x66ad2e
  66aac7:	cmp    DWORD PTR [rbp-0x4c],0x707
  66aace:	jg     0x66ad31
  66aad4:	mov    rax,QWORD PTR [rip+0x18239ed]        # 0x1e8e4c8 ; reloc g_GlobalVariable @ 0x1f67ea0
  66aadb:	mov    rax,QWORD PTR [rax+0x12a9e0]
  66aae2:	mov    edx,DWORD PTR [rbp-0x4c]
  66aae5:	mov    esi,edx
  66aae7:	mov    rdi,rax
  66aaea:	call   0x4d4f3c
  66aaef:	mov    QWORD PTR [rbp-0x40],rax
  66aaf3:	cmp    QWORD PTR [rbp-0x40],0x0
  66aaf8:	je     0x66ad34
  66aafe:	mov    DWORD PTR [rbp-0x34],0x0
  66ab05:	mov    rax,QWORD PTR [rbp-0x58]
  66ab09:	mov    QWORD PTR [rbp-0x30],rax
  66ab0d:	mov    rax,QWORD PTR [rbp-0x30]
  66ab11:	movzx  eax,BYTE PTR [rax+0x1]
  66ab15:	movzx  eax,al
  66ab18:	cmp    eax,0xe
  66ab1b:	ja     0x66aceb
  66ab21:	mov    eax,eax
  66ab23:	lea    rdx,[rax*4+0x0]
  66ab2b:	lea    rax,[rip+0xd408b6]        # 0x13ab3e8
  66ab32:	mov    eax,DWORD PTR [rdx+rax*1]
  66ab35:	movsxd rdx,eax
  66ab38:	lea    rax,[rip+0xd408a9]        # 0x13ab3e8
  66ab3f:	lea    rax,[rdx+rax*1]
  66ab43:	jmp    rax
  66ab45:	mov    rax,QWORD PTR [rbp-0x30]
  66ab49:	lea    rdx,[rax+0x2]
  66ab4d:	mov    rax,QWORD PTR [rbp-0x40]
  66ab51:	lea    rcx,[rax+0x874f8]
  66ab58:	mov    rax,QWORD PTR [rbp-0x40]
  66ab5c:	mov    rsi,rax
  66ab5f:	mov    rdi,rcx
  66ab62:	call   0xa253e4
  66ab67:	mov    DWORD PTR [rbp-0x34],eax
  66ab6a:	jmp    0x66aceb
  66ab6f:	mov    rax,QWORD PTR [rbp-0x30]
  66ab73:	lea    rcx,[rax+0x42]
  66ab77:	mov    rax,QWORD PTR [rbp-0x30]
  66ab7b:	lea    rdx,[rax+0x2]
  66ab7f:	mov    rax,QWORD PTR [rbp-0x40]
  66ab83:	lea    rbx,[rax+0x874f8]
  66ab8a:	mov    rax,QWORD PTR [rbp-0x40]
  66ab8e:	mov    rsi,rax
  66ab91:	mov    rdi,rbx
  66ab94:	call   0xa25490
  66ab99:	mov    DWORD PTR [rbp-0x34],eax
  66ab9c:	jmp    0x66aceb
  66aba1:	mov    rax,QWORD PTR [rbp-0x40]
  66aba5:	lea    rdx,[rax+0x874f8]
  66abac:	mov    rax,QWORD PTR [rbp-0x40]
  66abb0:	mov    rsi,rax
  66abb3:	mov    rdi,rdx
  66abb6:	call   0xa2553a
  66abbb:	mov    DWORD PTR [rbp-0x34],eax
  66abbe:	jmp    0x66aceb
  66abc3:	mov    rax,QWORD PTR [rbp-0x40]
  66abc7:	lea    rdx,[rax+0x874f8]
  66abce:	mov    rax,QWORD PTR [rbp-0x40]
  66abd2:	mov    rsi,rax
  66abd5:	mov    rdi,rdx
  66abd8:	call   0xa25588
  66abdd:	mov    DWORD PTR [rbp-0x34],eax
  66abe0:	mov    rax,QWORD PTR [rbp-0x40]
  66abe4:	mov    rdi,rax
  66abe7:	call   0x4e3452
  66abec:	mov    QWORD PTR [rbp-0x20],rax
  66abf0:	cmp    QWORD PTR [rbp-0x20],0x0
  66abf5:	je     0x66acea
  66abfb:	mov    rax,QWORD PTR [rbp-0x20]
  66abff:	lea    rdx,[rax+0xac]
  66ac06:	mov    rax,QWORD PTR [rbp-0x40]
  66ac0a:	add    rax,0x380
  66ac10:	mov    r8,rdx
  66ac13:	mov    rcx,rax
  66ac16:	lea    rdx,[rip+0xd40783]        # 0x13ab3a0 ; '[UnforceUnlock] [acc: %s] [rolename: %s] [Player Cancle Force Unlock]'
  66ac1d:	mov    esi,0x1
  66ac22:	mov    rax,QWORD PTR [rip+0x1822edf]        # 0x1e8db08 ; reloc g_PlayerActionLog @ 0x2154a80
  66ac29:	mov    rdi,rax
  66ac2c:	mov    eax,0x0
  66ac31:	call   0xf5f756
  66ac36:	jmp    0x66aceb
  66ac3b:	mov    rax,QWORD PTR [rbp-0x30]
  66ac3f:	lea    rdx,[rax+0x2]
  66ac43:	mov    rax,QWORD PTR [rbp-0x40]
  66ac47:	lea    rcx,[rax+0x874f8]
  66ac4e:	mov    rax,QWORD PTR [rbp-0x40]
  66ac52:	mov    rsi,rax
  66ac55:	mov    rdi,rcx
  66ac58:	call   0xa258c4
  66ac5d:	mov    DWORD PTR [rbp-0x34],eax
  66ac60:	jmp    0x66aceb
  66ac65:	mov    rax,QWORD PTR [rbp-0x30]
  66ac69:	lea    rdx,[rax+0x2]
  66ac6d:	mov    rax,QWORD PTR [rbp-0x40]
  66ac71:	lea    rcx,[rax+0x874f8]
  66ac78:	mov    rax,QWORD PTR [rbp-0x40]
  66ac7c:	mov    rsi,rax
  66ac7f:	mov    rdi,rcx
  66ac82:	call   0xa25a9a
  66ac87:	mov    DWORD PTR [rbp-0x34],eax
  66ac8a:	mov    rax,QWORD PTR [rbp-0x40]
  66ac8e:	add    rax,0x874f8
  66ac94:	mov    rdi,rax
  66ac97:	call   0xa259aa
  66ac9c:	mov    DWORD PTR [rbp-0x18],eax
  66ac9f:	mov    edx,DWORD PTR [rbp-0x18]
  66aca2:	mov    rax,QWORD PTR [rbp-0x40]
  66aca6:	mov    esi,0x4000000
  66acab:	mov    rdi,rax
  66acae:	call   0x4dcea8
  66acb3:	mov    eax,DWORD PTR [rbp-0x18]
  66acb6:	shl    eax,0x10
  66acb9:	or     eax,0x7
  66acbc:	mov    DWORD PTR [rbp-0x14],eax
  66acbf:	mov    rax,QWORD PTR [rbp-0x40]
  66acc3:	mov    eax,DWORD PTR [rax+0x2fc]
  66acc9:	mov    edx,DWORD PTR [rbp-0x14]
  66accc:	mov    ecx,edx
  66acce:	mov    edx,0x2b
  66acd3:	mov    esi,eax
  66acd5:	mov    rax,QWORD PTR [rip+0x1821d0c]        # 0x1e8c9e8 ; reloc g_GlobalFunction @ 0x210aec0
  66acdc:	lea    rdi,[rax+0x2950]
  66ace3:	call   0x64f77a
  66ace8:	jmp    0x66aceb
  66acea:	nop
  66aceb:	mov    eax,DWORD PTR [rbp-0x34]
  66acee:	mov    edx,eax
  66acf0:	shl    edx,0x10
  66acf3:	mov    rax,QWORD PTR [rbp-0x30]
  66acf7:	movzx  eax,BYTE PTR [rax+0x1]
  66acfb:	movzx  eax,al
  66acfe:	or     eax,edx
  66ad00:	mov    DWORD PTR [rbp-0x24],eax
  66ad03:	mov    rax,QWORD PTR [rbp-0x40]
  66ad07:	mov    eax,DWORD PTR [rax+0x2fc]
  66ad0d:	mov    edx,DWORD PTR [rbp-0x24]
  66ad10:	mov    ecx,edx
  66ad12:	mov    edx,0x2b
  66ad17:	mov    esi,eax
  66ad19:	mov    rax,QWORD PTR [rip+0x1821cc8]        # 0x1e8c9e8 ; reloc g_GlobalFunction @ 0x210aec0
  66ad20:	lea    rdi,[rax+0x2950]
  66ad27:	call   0x64f77a
  66ad2c:	jmp    0x66ad35
  66ad2e:	nop
  66ad2f:	jmp    0x66ad35
  66ad31:	nop
  66ad32:	jmp    0x66ad35
  66ad34:	nop
  66ad35:	add    rsp,0x58
  66ad39:	pop    rbx
  66ad3a:	leave
  66ad3b:	ret


# ARCHIVE ENTRY: gs-architecture-static-20261003/evidence/network-func-66ad3c.asm
; EH range 0x66ad3c..0x66b0bc, symbol KProtocolProcess::C2S_GestConventionOperation(int, unsigned char*, int)
  66ad3c:	push   rbp
  66ad3d:	mov    rbp,rsp
  66ad40:	push   rbx
  66ad41:	sub    rsp,0x58
  66ad45:	mov    QWORD PTR [rbp-0x38],rdi
  66ad49:	mov    DWORD PTR [rbp-0x3c],esi
  66ad4c:	mov    QWORD PTR [rbp-0x48],rdx
  66ad50:	mov    DWORD PTR [rbp-0x4c],ecx
  66ad53:	mov    DWORD PTR [rbp-0x2c],0x0
  66ad5a:	cmp    DWORD PTR [rbp-0x3c],0x0
  66ad5e:	jle    0x66b0ab
  66ad64:	cmp    DWORD PTR [rbp-0x3c],0x707
  66ad6b:	jg     0x66b0ae
  66ad71:	mov    rax,QWORD PTR [rip+0x1823750]        # 0x1e8e4c8 ; reloc g_GlobalVariable @ 0x1f67ea0
  66ad78:	mov    rax,QWORD PTR [rax+0x12a9e0]
  66ad7f:	mov    edx,DWORD PTR [rbp-0x3c]
  66ad82:	mov    esi,edx
  66ad84:	mov    rdi,rax
  66ad87:	call   0x4d4f3c
  66ad8c:	mov    QWORD PTR [rbp-0x28],rax
  66ad90:	cmp    QWORD PTR [rbp-0x28],0x0
  66ad95:	je     0x66b0b1
  66ad9b:	mov    rax,QWORD PTR [rbp-0x28]
  66ad9f:	mov    edx,DWORD PTR [rax+0x178]
  66ada5:	mov    rax,QWORD PTR [rip+0x182371c]        # 0x1e8e4c8 ; reloc g_GlobalVariable @ 0x1f67ea0
  66adac:	mov    rax,QWORD PTR [rax+0x12a9e8]
  66adb3:	mov    esi,edx
  66adb5:	mov    rdi,rax
  66adb8:	call   0x4bb42e
  66adbd:	mov    QWORD PTR [rbp-0x20],rax
  66adc1:	cmp    QWORD PTR [rbp-0x20],0x0
  66adc6:	je     0x66b0b4
  66adcc:	mov    rax,QWORD PTR [rbp-0x48]
  66add0:	mov    QWORD PTR [rbp-0x18],rax
  66add4:	mov    rax,QWORD PTR [rbp-0x18]
  66add8:	movzx  eax,BYTE PTR [rax+0x1]
  66addc:	movzx  eax,al
  66addf:	cmp    eax,0xa
  66ade2:	ja     0x66b0b5
  66ade8:	mov    eax,eax
  66adea:	lea    rdx,[rax*4+0x0]
  66adf2:	lea    rax,[rip+0xd40677]        # 0x13ab470
  66adf9:	mov    eax,DWORD PTR [rdx+rax*1]
  66adfc:	movsxd rdx,eax
  66adff:	lea    rax,[rip+0xd4066a]        # 0x13ab470
  66ae06:	lea    rax,[rdx+rax*1]
  66ae0a:	jmp    rax
  66ae0c:	lea    rdi,[rip+0xd40615]        # 0x13ab428 ; '\\script\\biwudahui\\tournament\\callback_function.lua'
  66ae13:	call   0xf5680b
  66ae18:	mov    DWORD PTR [rbp-0x2c],eax
  66ae1b:	mov    rax,QWORD PTR [rbp-0x28]
  66ae1f:	mov    edx,DWORD PTR [rbp-0x2c]
  66ae22:	mov    DWORD PTR [rsp],0x5
  66ae29:	lea    r9,[rip+0xd3fab3]        # 0x13aa8e3 ; 'd'
  66ae30:	mov    r8d,0x1
  66ae36:	lea    rcx,[rip+0xd4061e]        # 0x13ab45b ; 'OnButton'
  66ae3d:	mov    rsi,rax
  66ae40:	mov    rax,QWORD PTR [rip+0x1821ba1]        # 0x1e8c9e8 ; reloc g_GlobalFunction @ 0x210aec0
  66ae47:	mov    rdi,rax
  66ae4a:	mov    eax,0x0
  66ae4f:	call   0x4b223a
  66ae54:	jmp    0x66b0b5
  66ae59:	lea    rdi,[rip+0xd405c8]        # 0x13ab428 ; '\\script\\biwudahui\\tournament\\callback_function.lua'
  66ae60:	call   0xf5680b
  66ae65:	mov    DWORD PTR [rbp-0x2c],eax
  66ae68:	mov    rax,QWORD PTR [rbp-0x28]
  66ae6c:	mov    edx,DWORD PTR [rbp-0x2c]
  66ae6f:	mov    DWORD PTR [rsp],0x4
  66ae76:	lea    r9,[rip+0xd3fa66]        # 0x13aa8e3 ; 'd'
  66ae7d:	mov    r8d,0x0
  66ae83:	lea    rcx,[rip+0xd405d1]        # 0x13ab45b ; 'OnButton'
  66ae8a:	mov    rsi,rax
  66ae8d:	mov    rax,QWORD PTR [rip+0x1821b54]        # 0x1e8c9e8 ; reloc g_GlobalFunction @ 0x210aec0
  66ae94:	mov    rdi,rax
  66ae97:	mov    eax,0x0
  66ae9c:	call   0x4b223a
  66aea1:	jmp    0x66b0b5
  66aea6:	lea    rdi,[rip+0xd4057b]        # 0x13ab428 ; '\\script\\biwudahui\\tournament\\callback_function.lua'
  66aead:	call   0xf5680b
  66aeb2:	mov    DWORD PTR [rbp-0x2c],eax
  66aeb5:	mov    rax,QWORD PTR [rbp-0x28]
  66aeb9:	mov    edx,DWORD PTR [rbp-0x2c]
  66aebc:	mov    DWORD PTR [rsp],0x2
  66aec3:	lea    r9,[rip+0xd3fa19]        # 0x13aa8e3 ; 'd'
  66aeca:	mov    r8d,0x1
  66aed0:	lea    rcx,[rip+0xd40584]        # 0x13ab45b ; 'OnButton'
  66aed7:	mov    rsi,rax
  66aeda:	mov    rax,QWORD PTR [rip+0x1821b07]        # 0x1e8c9e8 ; reloc g_GlobalFunction @ 0x210aec0
  66aee1:	mov    rdi,rax
  66aee4:	mov    eax,0x0
  66aee9:	call   0x4b223a
  66aeee:	jmp    0x66b0b5
  66aef3:	lea    rdi,[rip+0xd4052e]        # 0x13ab428 ; '\\script\\biwudahui\\tournament\\callback_function.lua'
  66aefa:	call   0xf5680b
  66aeff:	mov    DWORD PTR [rbp-0x2c],eax
  66af02:	mov    rax,QWORD PTR [rbp-0x28]
  66af06:	mov    edx,DWORD PTR [rbp-0x2c]
  66af09:	mov    DWORD PTR [rsp],0x3
  66af10:	lea    r9,[rip+0xd3f9cc]        # 0x13aa8e3 ; 'd'
  66af17:	mov    r8d,0x1
  66af1d:	lea    rcx,[rip+0xd40537]        # 0x13ab45b ; 'OnButton'
  66af24:	mov    rsi,rax
  66af27:	mov    rax,QWORD PTR [rip+0x1821aba]        # 0x1e8c9e8 ; reloc g_GlobalFunction @ 0x210aec0
  66af2e:	mov    rdi,rax
  66af31:	mov    eax,0x0
  66af36:	call   0x4b223a
  66af3b:	jmp    0x66b0b5
  66af40:	lea    rdi,[rip+0xd404e1]        # 0x13ab428 ; '\\script\\biwudahui\\tournament\\callback_function.lua'
  66af47:	call   0xf5680b
  66af4c:	mov    DWORD PTR [rbp-0x2c],eax
  66af4f:	mov    rax,QWORD PTR [rbp-0x28]
  66af53:	mov    edx,DWORD PTR [rbp-0x2c]
  66af56:	mov    DWORD PTR [rsp],0x1
  66af5d:	lea    r9,[rip+0xd3f97f]        # 0x13aa8e3 ; 'd'
  66af64:	mov    r8d,0x0
  66af6a:	lea    rcx,[rip+0xd404ea]        # 0x13ab45b ; 'OnButton'
  66af71:	mov    rsi,rax
  66af74:	mov    rax,QWORD PTR [rip+0x1821a6d]        # 0x1e8c9e8 ; reloc g_GlobalFunction @ 0x210aec0
  66af7b:	mov    rdi,rax
  66af7e:	mov    eax,0x0
  66af83:	call   0x4b223a
  66af88:	jmp    0x66b0b5
  66af8d:	lea    rdi,[rip+0xd40494]        # 0x13ab428 ; '\\script\\biwudahui\\tournament\\callback_function.lua'
  66af94:	call   0xf5680b
  66af99:	mov    DWORD PTR [rbp-0x2c],eax
  66af9c:	mov    rax,QWORD PTR [rbp-0x28]
  66afa0:	mov    edx,DWORD PTR [rbp-0x2c]
  66afa3:	mov    DWORD PTR [rsp],0x6
  66afaa:	lea    r9,[rip+0xd3f932]        # 0x13aa8e3 ; 'd'
  66afb1:	mov    r8d,0x0
  66afb7:	lea    rcx,[rip+0xd4049d]        # 0x13ab45b ; 'OnButton'
  66afbe:	mov    rsi,rax
  66afc1:	mov    rax,QWORD PTR [rip+0x1821a20]        # 0x1e8c9e8 ; reloc g_GlobalFunction @ 0x210aec0
  66afc8:	mov    rdi,rax
  66afcb:	mov    eax,0x0
  66afd0:	call   0x4b223a
  66afd5:	jmp    0x66b0b5
  66afda:	lea    rdi,[rip+0xd40447]        # 0x13ab428 ; '\\script\\biwudahui\\tournament\\callback_function.lua'
  66afe1:	call   0xf5680b
  66afe6:	mov    DWORD PTR [rbp-0x2c],eax
  66afe9:	mov    rax,QWORD PTR [rbp-0x28]
  66afed:	mov    edx,DWORD PTR [rbp-0x2c]
  66aff0:	mov    DWORD PTR [rsp],0x7
  66aff7:	lea    r9,[rip+0xd3f8e5]        # 0x13aa8e3 ; 'd'
  66affe:	mov    r8d,0x0
  66b004:	lea    rcx,[rip+0xd40450]        # 0x13ab45b ; 'OnButton'
  66b00b:	mov    rsi,rax
  66b00e:	mov    rax,QWORD PTR [rip+0x18219d3]        # 0x1e8c9e8 ; reloc g_GlobalFunction @ 0x210aec0
  66b015:	mov    rdi,rax
  66b018:	mov    eax,0x0
  66b01d:	call   0x4b223a
  66b022:	jmp    0x66b0b5
  66b027:	mov    rax,QWORD PTR [rbp-0x18]
  66b02b:	mov    eax,DWORD PTR [rax+0x2]
  66b02e:	mov    rdx,QWORD PTR [rbp-0x28]
  66b032:	lea    rbx,[rdx+0x68f8]
  66b039:	mov    r8d,0x0
  66b03f:	mov    ecx,0x1
  66b044:	mov    edx,eax
  66b046:	mov    esi,0x2a5
  66b04b:	mov    rdi,rbx
  66b04e:	call   0x7e6212
  66b053:	jmp    0x66b0b5
  66b055:	mov    rax,QWORD PTR [rbp-0x28]
  66b059:	mov    rsi,rax
  66b05c:	mov    rax,QWORD PTR [rip+0x1820c8d]        # 0x1e8bcf0 ; reloc g_GestConvention @ 0x3800c20
  66b063:	mov    rdi,rax
  66b066:	call   0xaea32c
  66b06b:	jmp    0x66b0b5
  66b06d:	lea    rdi,[rip+0xd403b4]        # 0x13ab428 ; '\\script\\biwudahui\\tournament\\callback_function.lua'
  66b074:	call   0xf5680b
  66b079:	mov    DWORD PTR [rbp-0x2c],eax
  66b07c:	mov    rax,QWORD PTR [rbp-0x28]
  66b080:	mov    edx,DWORD PTR [rbp-0x2c]
  66b083:	mov    r9d,0x0
  66b089:	lea    r8,[rip+0xd402a4]        # 0x13ab334
  66b090:	lea    rcx,[rip+0xd403cd]        # 0x13ab464 ; 'OnOpenUI'
  66b097:	mov    rsi,rax
  66b09a:	mov    rax,QWORD PTR [rip+0x1821947]        # 0x1e8c9e8 ; reloc g_GlobalFunction @ 0x210aec0
  66b0a1:	mov    rdi,rax
  66b0a4:	call   0x4b170c
  66b0a9:	jmp    0x66b0b5
  66b0ab:	nop
  66b0ac:	jmp    0x66b0b5
  66b0ae:	nop
  66b0af:	jmp    0x66b0b5
  66b0b1:	nop
  66b0b2:	jmp    0x66b0b5
  66b0b4:	nop
  66b0b5:	add    rsp,0x58
  66b0b9:	pop    rbx
  66b0ba:	leave
  66b0bb:	ret


# ARCHIVE ENTRY: gs-architecture-static-20261003/evidence/network-func-66b0bc.asm
; EH range 0x66b0bc..0x66b164, symbol KProtocolProcess::C2S_GestConventionRankOp(int, unsigned char*, int)
  66b0bc:	push   rbp
  66b0bd:	mov    rbp,rsp
  66b0c0:	push   rbx
  66b0c1:	sub    rsp,0x38
  66b0c5:	mov    QWORD PTR [rbp-0x28],rdi
  66b0c9:	mov    DWORD PTR [rbp-0x2c],esi
  66b0cc:	mov    QWORD PTR [rbp-0x38],rdx
  66b0d0:	mov    DWORD PTR [rbp-0x3c],ecx
  66b0d3:	cmp    DWORD PTR [rbp-0x2c],0x0
  66b0d7:	jle    0x66b156
  66b0d9:	cmp    DWORD PTR [rbp-0x2c],0x707
  66b0e0:	jg     0x66b159
  66b0e2:	mov    rax,QWORD PTR [rip+0x18233df]        # 0x1e8e4c8 ; reloc g_GlobalVariable @ 0x1f67ea0
  66b0e9:	mov    rax,QWORD PTR [rax+0x12a9e0]
  66b0f0:	mov    edx,DWORD PTR [rbp-0x2c]
  66b0f3:	mov    esi,edx
  66b0f5:	mov    rdi,rax
  66b0f8:	call   0x4d4f3c
  66b0fd:	mov    QWORD PTR [rbp-0x20],rax
  66b101:	cmp    QWORD PTR [rbp-0x20],0x0
  66b106:	je     0x66b15c
  66b108:	mov    rax,QWORD PTR [rbp-0x38]
  66b10c:	mov    QWORD PTR [rbp-0x18],rax
  66b110:	mov    rax,QWORD PTR [rbp-0x18]
  66b114:	mov    esi,DWORD PTR [rax+0x6]
  66b117:	mov    rax,QWORD PTR [rbp-0x18]
  66b11b:	movzx  eax,WORD PTR [rax+0x4]
  66b11f:	movsx  ebx,ax
  66b122:	mov    rax,QWORD PTR [rbp-0x18]
  66b126:	movzx  eax,WORD PTR [rax+0x2]
  66b12a:	movsx  ecx,ax
  66b12d:	mov    rax,QWORD PTR [rbp-0x18]
  66b131:	movzx  eax,BYTE PTR [rax+0x1]
  66b135:	movzx  edx,al
  66b138:	mov    rax,QWORD PTR [rbp-0x20]
  66b13c:	mov    r9d,esi
  66b13f:	mov    r8d,ebx
  66b142:	mov    rsi,rax
  66b145:	mov    rax,QWORD PTR [rip+0x1820c84]        # 0x1e8bdd0 ; reloc g_GestConventionRank @ 0x3827200
  66b14c:	mov    rdi,rax
  66b14f:	call   0xaf1092
  66b154:	jmp    0x66b15d
  66b156:	nop
  66b157:	jmp    0x66b15d
  66b159:	nop
  66b15a:	jmp    0x66b15d
  66b15c:	nop
  66b15d:	add    rsp,0x38
  66b161:	pop    rbx
  66b162:	leave
  66b163:	ret


# ARCHIVE ENTRY: gs-architecture-static-20261003/evidence/network-func-66b164.asm
; EH range 0x66b164..0x66b57a, symbol KProtocolProcess::C2S_MasterPrentice(int, unsigned char*, int)
  66b164:	push   rbp
  66b165:	mov    rbp,rsp
  66b168:	push   rbx
  66b169:	sub    rsp,0xa8
  66b170:	mov    QWORD PTR [rbp-0x98],rdi
  66b177:	mov    DWORD PTR [rbp-0x9c],esi
  66b17d:	mov    QWORD PTR [rbp-0xa8],rdx
  66b184:	mov    DWORD PTR [rbp-0xac],ecx
  66b18a:	cmp    DWORD PTR [rbp-0x9c],0x0
  66b191:	jle    0x66b566
  66b197:	cmp    DWORD PTR [rbp-0x9c],0x707
  66b1a1:	jg     0x66b569
  66b1a7:	mov    rax,QWORD PTR [rip+0x182331a]        # 0x1e8e4c8 ; reloc g_GlobalVariable @ 0x1f67ea0
  66b1ae:	mov    rax,QWORD PTR [rax+0x12a9e0]
  66b1b5:	mov    edx,DWORD PTR [rbp-0x9c]
  66b1bb:	mov    esi,edx
  66b1bd:	mov    rdi,rax
  66b1c0:	call   0x4d4f3c
  66b1c5:	mov    QWORD PTR [rbp-0x90],rax
  66b1cc:	cmp    QWORD PTR [rbp-0x90],0x0
  66b1d4:	je     0x66b56c
  66b1da:	mov    rax,QWORD PTR [rbp-0xa8]
  66b1e1:	movzx  eax,BYTE PTR [rax+0x5]
  66b1e5:	movzx  eax,al
  66b1e8:	cmp    eax,0xe
  66b1eb:	ja     0x66b570
  66b1f1:	mov    eax,eax
  66b1f3:	lea    rdx,[rax*4+0x0]
  66b1fb:	lea    rax,[rip+0xd402f6]        # 0x13ab4f8
  66b202:	mov    eax,DWORD PTR [rdx+rax*1]
  66b205:	movsxd rdx,eax
  66b208:	lea    rax,[rip+0xd402e9]        # 0x13ab4f8
  66b20f:	lea    rax,[rdx+rax*1]
  66b213:	jmp    rax
  66b215:	mov    rax,QWORD PTR [rbp-0xa8]
  66b21c:	mov    QWORD PTR [rbp-0x88],rax
  66b223:	mov    rax,QWORD PTR [rbp-0x88]
  66b22a:	mov    eax,DWORD PTR [rax+0x6]
  66b22d:	mov    rdx,QWORD PTR [rbp-0x90]
  66b234:	lea    rbx,[rdx+0x90be8]
  66b23b:	mov    r8d,0x1
  66b241:	lea    rcx,[rip+0xd400ec]        # 0x13ab334
  66b248:	mov    edx,eax
  66b24a:	mov    esi,0x18
  66b24f:	mov    rdi,rbx
  66b252:	call   0xa840a0
  66b257:	jmp    0x66b570
  66b25c:	mov    rax,QWORD PTR [rbp-0xa8]
  66b263:	mov    QWORD PTR [rbp-0x80],rax
  66b267:	mov    rax,QWORD PTR [rbp-0x80]
  66b26b:	movzx  eax,BYTE PTR [rax+0xa]
  66b26f:	movzx  edx,al
  66b272:	mov    rax,QWORD PTR [rbp-0x80]
  66b276:	mov    eax,DWORD PTR [rax+0x6]
  66b279:	mov    rcx,QWORD PTR [rbp-0x90]
  66b280:	add    rcx,0x90be8
  66b287:	mov    esi,eax
  66b289:	mov    rdi,rcx
  66b28c:	call   0xa85dde
  66b291:	jmp    0x66b570
  66b296:	mov    rax,QWORD PTR [rbp-0xa8]
  66b29d:	mov    QWORD PTR [rbp-0x78],rax
  66b2a1:	mov    rax,QWORD PTR [rbp-0x78]
  66b2a5:	lea    rdx,[rax+0x6]
  66b2a9:	mov    rax,QWORD PTR [rbp-0x90]
  66b2b0:	add    rax,0x90be8
  66b2b6:	mov    r8d,0x1
  66b2bc:	mov    rcx,rdx
  66b2bf:	mov    edx,0x0
  66b2c4:	mov    esi,0x7
  66b2c9:	mov    rdi,rax
  66b2cc:	call   0xa840a0
  66b2d1:	jmp    0x66b570
  66b2d6:	mov    rax,QWORD PTR [rbp-0xa8]
  66b2dd:	mov    QWORD PTR [rbp-0x70],rax
  66b2e1:	lea    rdi,[rip+0xd401b8]        # 0x13ab4a0 ; '\\script\\master_prentice\\some_op.lua'
  66b2e8:	call   0xf5680b
  66b2ed:	mov    DWORD PTR [rbp-0x64],eax
  66b2f0:	mov    rax,QWORD PTR [rbp-0x70]
  66b2f4:	lea    rcx,[rax+0x6]
  66b2f8:	mov    rax,QWORD PTR [rbp-0x90]
  66b2ff:	mov    edx,DWORD PTR [rbp-0x64]
  66b302:	mov    r9d,0x0
  66b308:	mov    r8,rcx
  66b30b:	lea    rcx,[rip+0xd401b2]        # 0x13ab4c4 ; '_master_transfer'
  66b312:	mov    rsi,rax
  66b315:	mov    rax,QWORD PTR [rip+0x18216cc]        # 0x1e8c9e8 ; reloc g_GlobalFunction @ 0x210aec0
  66b31c:	mov    rdi,rax
  66b31f:	call   0x4b170c
  66b324:	jmp    0x66b570
  66b329:	mov    rax,QWORD PTR [rbp-0xa8]
  66b330:	mov    QWORD PTR [rbp-0x60],rax
  66b334:	lea    rdi,[rip+0xd40165]        # 0x13ab4a0 ; '\\script\\master_prentice\\some_op.lua'
  66b33b:	call   0xf5680b
  66b340:	mov    DWORD PTR [rbp-0x54],eax
  66b343:	mov    rax,QWORD PTR [rbp-0x60]
  66b347:	lea    rcx,[rax+0x6]
  66b34b:	mov    rax,QWORD PTR [rbp-0x90]
  66b352:	mov    edx,DWORD PTR [rbp-0x54]
  66b355:	mov    r9d,0x0
  66b35b:	mov    r8,rcx
  66b35e:	lea    rcx,[rip+0xd40170]        # 0x13ab4d5 ; '_master_lalala'
  66b365:	mov    rsi,rax
  66b368:	mov    rax,QWORD PTR [rip+0x1821679]        # 0x1e8c9e8 ; reloc g_GlobalFunction @ 0x210aec0
  66b36f:	mov    rdi,rax
  66b372:	call   0x4b170c
  66b377:	jmp    0x66b570
  66b37c:	mov    rax,QWORD PTR [rbp-0xa8]
  66b383:	mov    QWORD PTR [rbp-0x50],rax
  66b387:	lea    rdi,[rip+0xd40112]        # 0x13ab4a0 ; '\\script\\master_prentice\\some_op.lua'
  66b38e:	call   0xf5680b
  66b393:	mov    DWORD PTR [rbp-0x44],eax
  66b396:	mov    rax,QWORD PTR [rbp-0x50]
  66b39a:	lea    rcx,[rax+0x6]
  66b39e:	mov    rax,QWORD PTR [rbp-0x90]
  66b3a5:	mov    edx,DWORD PTR [rbp-0x44]
  66b3a8:	mov    r9d,0x0
  66b3ae:	mov    r8,rcx
  66b3b1:	lea    rcx,[rip+0xd4012c]        # 0x13ab4e4 ; '_prentice_transfer'
  66b3b8:	mov    rsi,rax
  66b3bb:	mov    rax,QWORD PTR [rip+0x1821626]        # 0x1e8c9e8 ; reloc g_GlobalFunction @ 0x210aec0
  66b3c2:	mov    rdi,rax
  66b3c5:	call   0x4b170c
  66b3ca:	jmp    0x66b570
  66b3cf:	mov    rax,QWORD PTR [rbp-0xa8]
  66b3d6:	mov    QWORD PTR [rbp-0x40],rax
  66b3da:	mov    rax,QWORD PTR [rbp-0x90]
  66b3e1:	add    rax,0x90be8
  66b3e7:	mov    r8d,0x1
  66b3ed:	mov    ecx,0x0
  66b3f2:	mov    edx,0x0
  66b3f7:	mov    esi,0x6
  66b3fc:	mov    rdi,rax
  66b3ff:	call   0xa840a0
  66b404:	jmp    0x66b570
  66b409:	mov    rax,QWORD PTR [rbp-0xa8]
  66b410:	mov    QWORD PTR [rbp-0x38],rax
  66b414:	mov    rax,QWORD PTR [rbp-0x90]
  66b41b:	add    rax,0x68f8
  66b421:	mov    esi,0x50a
  66b426:	mov    rdi,rax
  66b429:	call   0x7e61e2
  66b42e:	mov    rdx,QWORD PTR [rbp-0x90]
  66b435:	lea    rbx,[rdx+0x90be8]
  66b43c:	mov    ecx,0x0
  66b441:	mov    edx,eax
  66b443:	mov    esi,0x11
  66b448:	mov    rdi,rbx
  66b44b:	call   0xa84322
  66b450:	jmp    0x66b570
  66b455:	mov    rax,QWORD PTR [rbp-0xa8]
  66b45c:	mov    QWORD PTR [rbp-0x30],rax
  66b460:	mov    rax,QWORD PTR [rbp-0x30]
  66b464:	mov    eax,DWORD PTR [rax+0x6]
  66b467:	mov    rdx,QWORD PTR [rbp-0x90]
  66b46e:	lea    rbx,[rdx+0x90be8]
  66b475:	mov    ecx,0x0
  66b47a:	mov    edx,eax
  66b47c:	mov    esi,0x10
  66b481:	mov    rdi,rbx
  66b484:	call   0xa84322
  66b489:	jmp    0x66b570
  66b48e:	mov    rax,QWORD PTR [rbp-0xa8]
  66b495:	mov    QWORD PTR [rbp-0x28],rax
  66b499:	mov    rax,QWORD PTR [rbp-0x28]
  66b49d:	lea    rdx,[rax+0x6]
  66b4a1:	mov    rax,QWORD PTR [rbp-0x90]
  66b4a8:	add    rax,0x90be8
  66b4ae:	mov    rcx,rdx
  66b4b1:	mov    edx,0x0
  66b4b6:	mov    esi,0x8
  66b4bb:	mov    rdi,rax
  66b4be:	call   0xa84322
  66b4c3:	jmp    0x66b570
  66b4c8:	mov    rax,QWORD PTR [rbp-0xa8]
  66b4cf:	mov    QWORD PTR [rbp-0x20],rax
  66b4d3:	mov    rax,QWORD PTR [rbp-0x20]
  66b4d7:	lea    rdx,[rax+0x6]
  66b4db:	mov    rax,QWORD PTR [rbp-0x20]
  66b4df:	mov    eax,DWORD PTR [rax+0x26]
  66b4e2:	mov    rcx,QWORD PTR [rbp-0x90]
  66b4e9:	lea    rbx,[rcx+0x90be8]
  66b4f0:	mov    rcx,rdx
  66b4f3:	mov    edx,eax
  66b4f5:	mov    esi,0xe
  66b4fa:	mov    rdi,rbx
  66b4fd:	call   0xa84322
  66b502:	jmp    0x66b570
  66b504:	mov    rax,QWORD PTR [rbp-0xa8]
  66b50b:	mov    QWORD PTR [rbp-0x18],rax
  66b50f:	mov    rax,QWORD PTR [rbp-0x18]
  66b513:	lea    rdx,[rax+0x6]
  66b517:	mov    rax,QWORD PTR [rbp-0x18]
  66b51b:	mov    eax,DWORD PTR [rax+0x26]
  66b51e:	mov    rcx,QWORD PTR [rbp-0x90]
  66b525:	lea    rbx,[rcx+0x90be8]
  66b52c:	mov    rcx,rdx
  66b52f:	mov    edx,eax
  66b531:	mov    esi,0xf
  66b536:	mov    rdi,rbx
  66b539:	call   0xa84322
  66b53e:	jmp    0x66b570
  66b540:	mov    rax,QWORD PTR [rbp-0x90]
  66b547:	add    rax,0x90be8
  66b54d:	mov    ecx,0x0
  66b552:	mov    edx,0x0
  66b557:	mov    esi,0x0
  66b55c:	mov    rdi,rax
  66b55f:	call   0xa84322
  66b564:	jmp    0x66b570
  66b566:	nop
  66b567:	jmp    0x66b570
  66b569:	nop
  66b56a:	jmp    0x66b570
  66b56c:	nop
  66b56d:	jmp    0x66b570
  66b56f:	nop
  66b570:	add    rsp,0xa8
  66b577:	pop    rbx
  66b578:	leave
  66b579:	ret


# ARCHIVE ENTRY: gs-architecture-static-20261003/evidence/network-func-66b57a.asm
; EH range 0x66b57a..0x66b712, symbol KProtocolProcess::C2S_BaGuaSuit(int, unsigned char*, int)
  66b57a:	push   rbp
  66b57b:	mov    rbp,rsp
  66b57e:	sub    rsp,0x40
  66b582:	mov    QWORD PTR [rbp-0x28],rdi
  66b586:	mov    DWORD PTR [rbp-0x2c],esi
  66b589:	mov    QWORD PTR [rbp-0x38],rdx
  66b58d:	mov    DWORD PTR [rbp-0x3c],ecx
  66b590:	mov    rax,QWORD PTR [rbp-0x38]
  66b594:	mov    QWORD PTR [rbp-0x20],rax
  66b598:	mov    rax,QWORD PTR [rip+0x1822f29]        # 0x1e8e4c8 ; reloc g_GlobalVariable @ 0x1f67ea0
  66b59f:	mov    rax,QWORD PTR [rax+0x12a9e0]
  66b5a6:	mov    edx,DWORD PTR [rbp-0x2c]
  66b5a9:	mov    esi,edx
  66b5ab:	mov    rdi,rax
  66b5ae:	call   0x4d4f3c
  66b5b3:	mov    QWORD PTR [rbp-0x18],rax
  66b5b7:	cmp    QWORD PTR [rbp-0x18],0x0
  66b5bc:	je     0x66b70f
  66b5c2:	mov    rax,QWORD PTR [rbp-0x20]
  66b5c6:	movzx  eax,BYTE PTR [rax+0x1]
  66b5ca:	movzx  eax,al
  66b5cd:	cmp    eax,0x1
  66b5d0:	je     0x66b637
  66b5d2:	cmp    eax,0x2
  66b5d5:	je     0x66b6e8
  66b5db:	test   eax,eax
  66b5dd:	jne    0x66b70f
  66b5e3:	mov    rax,QWORD PTR [rbp-0x20]
  66b5e7:	mov    edx,DWORD PTR [rax+0x2]
  66b5ea:	mov    rax,QWORD PTR [rbp-0x18]
  66b5ee:	mov    rsi,rax
  66b5f1:	mov    rax,QWORD PTR [rip+0x1822ed0]        # 0x1e8e4c8 ; reloc g_GlobalVariable @ 0x1f67ea0
  66b5f8:	lea    rdi,[rax+0x12e868]
  66b5ff:	call   0xa95448
  66b604:	test   eax,eax
  66b606:	setne  al
  66b609:	test   al,al
  66b60b:	je     0x66b708
  66b611:	mov    rax,QWORD PTR [rbp-0x20]
  66b615:	mov    edx,DWORD PTR [rax+0x2]
  66b618:	mov    rax,QWORD PTR [rbp-0x18]
  66b61c:	mov    rsi,rax
  66b61f:	mov    rax,QWORD PTR [rip+0x1822ea2]        # 0x1e8e4c8 ; reloc g_GlobalVariable @ 0x1f67ea0
  66b626:	lea    rdi,[rax+0x12e868]
  66b62d:	call   0xa95790
  66b632:	jmp    0x66b70f
  66b637:	mov    rax,QWORD PTR [rbp-0x18]
  66b63b:	add    rax,0x560
  66b641:	mov    edx,0x0
  66b646:	mov    esi,0x0
  66b64b:	mov    rdi,rax
  66b64e:	call   0x74401a
  66b653:	mov    DWORD PTR [rbp-0xc],eax
  66b656:	cmp    DWORD PTR [rbp-0xc],0x0
  66b65a:	jle    0x66b70b
  66b660:	mov    eax,DWORD PTR [rbp-0xc]
  66b663:	mov    rcx,QWORD PTR [rbp-0x18]
  66b667:	movsxd rdx,eax
  66b66a:	mov    rax,rdx
  66b66d:	shl    rax,0x2
  66b671:	add    rax,rdx
  66b674:	shl    rax,0x2
  66b678:	lea    rax,[rcx+rax*1]
  66b67c:	add    rax,0x640
  66b682:	mov    edx,DWORD PTR [rax+0x10]
  66b685:	mov    rax,QWORD PTR [rip+0x1822e3c]        # 0x1e8e4c8 ; reloc g_GlobalVariable @ 0x1f67ea0
  66b68c:	mov    rax,QWORD PTR [rax+0x12a9f8]
  66b693:	mov    esi,edx
  66b695:	mov    rdi,rax
  66b698:	call   0x4f3e80
  66b69d:	mov    QWORD PTR [rbp-0x8],rax
  66b6a1:	mov    rdx,QWORD PTR [rbp-0x8]
  66b6a5:	mov    rax,QWORD PTR [rbp-0x18]
  66b6a9:	mov    rsi,rax
  66b6ac:	mov    rax,QWORD PTR [rip+0x1822e15]        # 0x1e8e4c8 ; reloc g_GlobalVariable @ 0x1f67ea0
  66b6b3:	lea    rdi,[rax+0x12e868]
  66b6ba:	call   0xa95f74
  66b6bf:	test   eax,eax
  66b6c1:	setne  al
  66b6c4:	test   al,al
  66b6c6:	je     0x66b70e
  66b6c8:	mov    rdx,QWORD PTR [rbp-0x8]
  66b6cc:	mov    rax,QWORD PTR [rbp-0x18]
  66b6d0:	mov    rsi,rax
  66b6d3:	mov    rax,QWORD PTR [rip+0x1822dee]        # 0x1e8e4c8 ; reloc g_GlobalVariable @ 0x1f67ea0
  66b6da:	lea    rdi,[rax+0x12e868]
  66b6e1:	call   0xa96004
  66b6e6:	jmp    0x66b70f
  66b6e8:	mov    rdx,QWORD PTR [rbp-0x20]
  66b6ec:	mov    rax,QWORD PTR [rbp-0x18]
  66b6f0:	mov    rsi,rax
  66b6f3:	mov    rax,QWORD PTR [rip+0x1822dce]        # 0x1e8e4c8 ; reloc g_GlobalVariable @ 0x1f67ea0
  66b6fa:	lea    rdi,[rax+0x12e868]
  66b701:	call   0xa97404
  66b706:	jmp    0x66b70f
  66b708:	nop
  66b709:	jmp    0x66b70f
  66b70b:	nop
  66b70c:	jmp    0x66b70f
  66b70e:	nop
  66b70f:	leave
  66b710:	ret
  66b711:	nop


# ARCHIVE ENTRY: gs-architecture-static-20261003/evidence/network-func-66b712.asm
; EH range 0x66b712..0x66b778, symbol KProtocolProcess::C2S_UpgradeSwordCollectorEquipmentUpgrade(int, unsigned char*, int)
  66b712:	push   rbp
  66b713:	mov    rbp,rsp
  66b716:	sub    rsp,0x30
  66b71a:	mov    QWORD PTR [rbp-0x18],rdi
  66b71e:	mov    DWORD PTR [rbp-0x1c],esi
  66b721:	mov    QWORD PTR [rbp-0x28],rdx
  66b725:	mov    DWORD PTR [rbp-0x2c],ecx
  66b728:	mov    QWORD PTR [rbp-0x10],0x0
  66b730:	mov    rax,QWORD PTR [rip+0x1822d91]        # 0x1e8e4c8 ; reloc g_GlobalVariable @ 0x1f67ea0
  66b737:	mov    rax,QWORD PTR [rax+0x12a9e0]
  66b73e:	mov    edx,DWORD PTR [rbp-0x1c]
  66b741:	mov    esi,edx
  66b743:	mov    rdi,rax
  66b746:	call   0x4d4f3c
  66b74b:	mov    QWORD PTR [rbp-0x8],rax
  66b74f:	cmp    QWORD PTR [rbp-0x8],0x0
  66b754:	je     0x66b772
  66b756:	cmp    DWORD PTR [rbp-0x2c],0x0
  66b75a:	je     0x66b775
  66b75c:	call   0x67254e
  66b761:	mov    rdx,QWORD PTR [rbp-0x8]
  66b765:	mov    rsi,rdx
  66b768:	mov    rdi,rax
  66b76b:	call   0xb4d1f2
  66b770:	jmp    0x66b776
  66b772:	nop
  66b773:	jmp    0x66b776
  66b775:	nop
  66b776:	leave
  66b777:	ret


# ARCHIVE ENTRY: gs-architecture-static-20261003/evidence/network-func-66b778.asm
; EH range 0x66b778..0x66b7de, symbol KProtocolProcess::C2S_UpgradeSwordCollectorEquipmentClean(int, unsigned char*, int)
  66b778:	push   rbp
  66b779:	mov    rbp,rsp
  66b77c:	sub    rsp,0x30
  66b780:	mov    QWORD PTR [rbp-0x18],rdi
  66b784:	mov    DWORD PTR [rbp-0x1c],esi
  66b787:	mov    QWORD PTR [rbp-0x28],rdx
  66b78b:	mov    DWORD PTR [rbp-0x2c],ecx
  66b78e:	mov    QWORD PTR [rbp-0x10],0x0
  66b796:	mov    rax,QWORD PTR [rip+0x1822d2b]        # 0x1e8e4c8 ; reloc g_GlobalVariable @ 0x1f67ea0
  66b79d:	mov    rax,QWORD PTR [rax+0x12a9e0]
  66b7a4:	mov    edx,DWORD PTR [rbp-0x1c]
  66b7a7:	mov    esi,edx
  66b7a9:	mov    rdi,rax
  66b7ac:	call   0x4d4f3c
  66b7b1:	mov    QWORD PTR [rbp-0x8],rax
  66b7b5:	cmp    QWORD PTR [rbp-0x8],0x0
  66b7ba:	je     0x66b7d8
  66b7bc:	cmp    DWORD PTR [rbp-0x2c],0x0
  66b7c0:	je     0x66b7db
  66b7c2:	call   0x67254e
  66b7c7:	mov    rdx,QWORD PTR [rbp-0x8]
  66b7cb:	mov    rsi,rdx
  66b7ce:	mov    rdi,rax
  66b7d1:	call   0xb4d6ce
  66b7d6:	jmp    0x66b7dc
  66b7d8:	nop
  66b7d9:	jmp    0x66b7dc
  66b7db:	nop
  66b7dc:	leave
  66b7dd:	ret


# ARCHIVE ENTRY: gs-architecture-static-20261003/evidence/network-func-66b7de.asm
; EH range 0x66b7de..0x66b844, symbol KProtocolProcess::C2S_ComposeSilingMountBegin(int, unsigned char*, int)
  66b7de:	push   rbp
  66b7df:	mov    rbp,rsp
  66b7e2:	sub    rsp,0x30
  66b7e6:	mov    QWORD PTR [rbp-0x18],rdi
  66b7ea:	mov    DWORD PTR [rbp-0x1c],esi
  66b7ed:	mov    QWORD PTR [rbp-0x28],rdx
  66b7f1:	mov    DWORD PTR [rbp-0x2c],ecx
  66b7f4:	mov    QWORD PTR [rbp-0x10],0x0
  66b7fc:	mov    rax,QWORD PTR [rip+0x1822cc5]        # 0x1e8e4c8 ; reloc g_GlobalVariable @ 0x1f67ea0
  66b803:	mov    rax,QWORD PTR [rax+0x12a9e0]
  66b80a:	mov    edx,DWORD PTR [rbp-0x1c]
  66b80d:	mov    esi,edx
  66b80f:	mov    rdi,rax
  66b812:	call   0x4d4f3c
  66b817:	mov    QWORD PTR [rbp-0x8],rax
  66b81b:	cmp    QWORD PTR [rbp-0x8],0x0
  66b820:	je     0x66b83e
  66b822:	cmp    DWORD PTR [rbp-0x2c],0x0
  66b826:	je     0x66b841
  66b828:	call   0x67255b
  66b82d:	mov    rdx,QWORD PTR [rbp-0x8]
  66b831:	mov    rsi,rdx
  66b834:	mov    rdi,rax
  66b837:	call   0xb57f7a
  66b83c:	jmp    0x66b842
  66b83e:	nop
  66b83f:	jmp    0x66b842
  66b841:	nop
  66b842:	leave
  66b843:	ret


# ARCHIVE ENTRY: gs-architecture-static-20261003/evidence/network-func-66b844.asm
; EH range 0x66b844..0x66b8aa, symbol KProtocolProcess::C2S_ComposeSilingMountCancel(int, unsigned char*, int)
  66b844:	push   rbp
  66b845:	mov    rbp,rsp
  66b848:	sub    rsp,0x30
  66b84c:	mov    QWORD PTR [rbp-0x18],rdi
  66b850:	mov    DWORD PTR [rbp-0x1c],esi
  66b853:	mov    QWORD PTR [rbp-0x28],rdx
  66b857:	mov    DWORD PTR [rbp-0x2c],ecx
  66b85a:	mov    QWORD PTR [rbp-0x10],0x0
  66b862:	mov    rax,QWORD PTR [rip+0x1822c5f]        # 0x1e8e4c8 ; reloc g_GlobalVariable @ 0x1f67ea0
  66b869:	mov    rax,QWORD PTR [rax+0x12a9e0]
  66b870:	mov    edx,DWORD PTR [rbp-0x1c]
  66b873:	mov    esi,edx
  66b875:	mov    rdi,rax
  66b878:	call   0x4d4f3c
  66b87d:	mov    QWORD PTR [rbp-0x8],rax
  66b881:	cmp    QWORD PTR [rbp-0x8],0x0
  66b886:	je     0x66b8a4
  66b888:	cmp    DWORD PTR [rbp-0x2c],0x0
  66b88c:	je     0x66b8a7
  66b88e:	call   0x67255b
  66b893:	mov    rdx,QWORD PTR [rbp-0x8]
  66b897:	mov    rsi,rdx
  66b89a:	mov    rdi,rax
  66b89d:	call   0xb5865e
  66b8a2:	jmp    0x66b8a8
  66b8a4:	nop
  66b8a5:	jmp    0x66b8a8
  66b8a7:	nop
  66b8a8:	leave
  66b8a9:	ret


# ARCHIVE ENTRY: gs-architecture-static-20261003/evidence/network-func-66b8aa.asm
; EH range 0x66b8aa..0x66b948, symbol KProtocolProcess::C2S_GetNewbieGift(int, unsigned char*, int)
  66b8aa:	push   rbp
  66b8ab:	mov    rbp,rsp
  66b8ae:	push   rbx
  66b8af:	sub    rsp,0x48
  66b8b3:	mov    QWORD PTR [rbp-0x28],rdi
  66b8b7:	mov    DWORD PTR [rbp-0x2c],esi
  66b8ba:	mov    QWORD PTR [rbp-0x38],rdx
  66b8be:	mov    DWORD PTR [rbp-0x3c],ecx
  66b8c1:	mov    eax,DWORD PTR [rbp-0x3c]
  66b8c4:	cmp    eax,0x4
  66b8c7:	jbe    0x66b940
  66b8c9:	mov    rax,QWORD PTR [rbp-0x38]
  66b8cd:	mov    QWORD PTR [rbp-0x20],rax
  66b8d1:	mov    rax,QWORD PTR [rip+0x1822bf0]        # 0x1e8e4c8 ; reloc g_GlobalVariable @ 0x1f67ea0
  66b8d8:	mov    rax,QWORD PTR [rax+0x12a9e0]
  66b8df:	mov    edx,DWORD PTR [rbp-0x2c]
  66b8e2:	mov    esi,edx
  66b8e4:	mov    rdi,rax
  66b8e7:	call   0x4d4f3c
  66b8ec:	mov    QWORD PTR [rbp-0x18],rax
  66b8f0:	cmp    QWORD PTR [rbp-0x18],0x0
  66b8f5:	je     0x66b941
  66b8f7:	mov    rax,QWORD PTR [rbp-0x20]
  66b8fb:	mov    ebx,DWORD PTR [rax+0x1]
  66b8fe:	lea    rdi,[rip+0xd3fc33]        # 0x13ab538 ; '\\script\\global\\newbie_gift.lua'
  66b905:	call   0xf5680b
  66b90a:	mov    edx,eax
  66b90c:	mov    rax,QWORD PTR [rbp-0x18]
  66b910:	mov    DWORD PTR [rsp],ebx
  66b913:	lea    r9,[rip+0xd3efc9]        # 0x13aa8e3 ; 'd'
  66b91a:	mov    r8d,0x0
  66b920:	lea    rcx,[rip+0xd3fc30]        # 0x13ab557 ; 'GetAward'
  66b927:	mov    rsi,rax
  66b92a:	mov    rax,QWORD PTR [rip+0x18210b7]        # 0x1e8c9e8 ; reloc g_GlobalFunction @ 0x210aec0
  66b931:	mov    rdi,rax
  66b934:	mov    eax,0x0
  66b939:	call   0x4b223a
  66b93e:	jmp    0x66b941
  66b940:	nop
  66b941:	add    rsp,0x48
  66b945:	pop    rbx
  66b946:	leave
  66b947:	ret


# ARCHIVE ENTRY: gs-architecture-static-20261003/evidence/network-func-66b948.asm
; EH range 0x66b948..0x66b9d2, symbol KProtocolProcess::C2S_QueryPlayerPos(int, unsigned char*, int)
  66b948:	push   rbp
  66b949:	mov    rbp,rsp
  66b94c:	sub    rsp,0x30
  66b950:	mov    QWORD PTR [rbp-0x18],rdi
  66b954:	mov    DWORD PTR [rbp-0x1c],esi
  66b957:	mov    QWORD PTR [rbp-0x28],rdx
  66b95b:	mov    DWORD PTR [rbp-0x2c],ecx
  66b95e:	mov    rax,QWORD PTR [rip+0x1822b63]        # 0x1e8e4c8 ; reloc g_GlobalVariable @ 0x1f67ea0
  66b965:	mov    rax,QWORD PTR [rax+0x12a9e0]
  66b96c:	mov    edx,DWORD PTR [rbp-0x1c]
  66b96f:	mov    esi,edx
  66b971:	mov    rdi,rax
  66b974:	call   0x4d4f3c
  66b979:	mov    QWORD PTR [rbp-0x10],rax
  66b97d:	cmp    QWORD PTR [rbp-0x10],0x0
  66b982:	je     0x66b9a1
  66b984:	mov    rax,QWORD PTR [rbp-0x10]
  66b988:	add    rax,0x871e0
  66b98e:	mov    rdi,rax
  66b991:	call   0x6240be
  66b996:	test   eax,eax
  66b998:	je     0x66b9a1
  66b99a:	mov    eax,0x1
  66b99f:	jmp    0x66b9a6
  66b9a1:	mov    eax,0x0
  66b9a6:	test   al,al
  66b9a8:	je     0x66b9cf
  66b9aa:	mov    rax,QWORD PTR [rbp-0x28]
  66b9ae:	mov    QWORD PTR [rbp-0x8],rax
  66b9b2:	mov    rax,QWORD PTR [rbp-0x8]
  66b9b6:	lea    rdx,[rax+0x1]
  66b9ba:	mov    rax,QWORD PTR [rbp-0x10]
  66b9be:	add    rax,0x871e0
  66b9c4:	mov    rsi,rdx
  66b9c7:	mov    rdi,rax
  66b9ca:	call   0x62416a
  66b9cf:	leave
  66b9d0:	ret
  66b9d1:	nop


# ARCHIVE ENTRY: gs-architecture-static-20261003/evidence/network-func-66b9d2.asm
; EH range 0x66b9d2..0x66bd94, symbol KProtocolProcess::C2S_Mail_Operation(int, unsigned char*, int)
  66b9d2:	push   rbp
  66b9d3:	mov    rbp,rsp
  66b9d6:	push   r12
  66b9d8:	push   rbx
  66b9d9:	sub    rsp,0xa0
  66b9e0:	mov    QWORD PTR [rbp-0x98],rdi
  66b9e7:	mov    DWORD PTR [rbp-0x9c],esi
  66b9ed:	mov    QWORD PTR [rbp-0xa8],rdx
  66b9f4:	mov    DWORD PTR [rbp-0xac],ecx
  66b9fa:	mov    rax,QWORD PTR [rip+0x1822ac7]        # 0x1e8e4c8 ; reloc g_GlobalVariable @ 0x1f67ea0
  66ba01:	mov    rax,QWORD PTR [rax+0x12a9e0]
  66ba08:	mov    edx,DWORD PTR [rbp-0x9c]
  66ba0e:	mov    esi,edx
  66ba10:	mov    rdi,rax
  66ba13:	call   0x4d4f3c
  66ba18:	mov    QWORD PTR [rbp-0x50],rax
  66ba1c:	mov    rax,QWORD PTR [rbp-0xa8]
  66ba23:	mov    QWORD PTR [rbp-0x48],rax
  66ba27:	cmp    QWORD PTR [rbp-0x50],0x0
  66ba2c:	je     0x66bd84
  66ba32:	cmp    QWORD PTR [rbp-0x48],0x0
  66ba37:	je     0x66bd87
  66ba3d:	mov    rax,QWORD PTR [rbp-0x48]
  66ba41:	movzx  eax,BYTE PTR [rax+0x5]
  66ba45:	movzx  eax,al
  66ba48:	cmp    eax,0x9
  66ba4b:	ja     0x66bd88
  66ba51:	mov    eax,eax
  66ba53:	lea    rdx,[rax*4+0x0]
  66ba5b:	lea    rax,[rip+0xd3fafe]        # 0x13ab560
  66ba62:	mov    eax,DWORD PTR [rdx+rax*1]
  66ba65:	movsxd rdx,eax
  66ba68:	lea    rax,[rip+0xd3faf1]        # 0x13ab560
  66ba6f:	lea    rax,[rdx+rax*1]
  66ba73:	jmp    rax
  66ba75:	mov    rax,QWORD PTR [rbp-0xa8]
  66ba7c:	mov    QWORD PTR [rbp-0x40],rax
  66ba80:	mov    rax,QWORD PTR [rbp-0x40]
  66ba84:	add    rax,0x6
  66ba88:	mov    QWORD PTR [rbp-0x38],rax
  66ba8c:	mov    rdx,QWORD PTR [rbp-0x38]
  66ba90:	mov    rax,QWORD PTR [rbp-0x50]
  66ba94:	mov    rsi,rax
  66ba97:	mov    rax,QWORD PTR [rip+0x1822a2a]        # 0x1e8e4c8 ; reloc g_GlobalVariable @ 0x1f67ea0
  66ba9e:	lea    rdi,[rax+0x130a28]
  66baa5:	call   0xc30802
  66baaa:	jmp    0x66bd88
  66baaf:	mov    rax,QWORD PTR [rbp-0xa8]
  66bab6:	mov    QWORD PTR [rbp-0x30],rax
  66baba:	mov    rax,QWORD PTR [rbp-0x30]
  66babe:	mov    rbx,QWORD PTR [rax+0x26]
  66bac2:	lea    rax,[rbp-0x81]
  66bac9:	mov    rdi,rax
  66bacc:	call   0x44be68
  66bad1:	mov    rax,QWORD PTR [rbp-0x30]
  66bad5:	lea    rcx,[rax+0x6]
  66bad9:	lea    rdx,[rbp-0x81]
  66bae0:	lea    rax,[rbp-0x90]
  66bae7:	mov    rsi,rcx
  66baea:	mov    rdi,rax
  66baed:	call   0x44c1c8
  66baf2:	lea    rax,[rbp-0x90]
  66baf9:	mov    rdx,rbx
  66bafc:	mov    rsi,rax
  66baff:	mov    rax,QWORD PTR [rip+0x18229c2]        # 0x1e8e4c8 ; reloc g_GlobalVariable @ 0x1f67ea0
  66bb06:	lea    rdi,[rax+0x130a28]
  66bb0d:	call   0xc313d6
  66bb12:	jmp    0x66bb30
  66bb14:	mov    ebx,edx
  66bb16:	mov    r12,rax
  66bb19:	lea    rax,[rbp-0x90]
  66bb20:	mov    rdi,rax
  66bb23:	call   0x44c1a8
  66bb28:	mov    rax,r12
  66bb2b:	movsxd rdx,ebx
  66bb2e:	jmp    0x66bb41
  66bb30:	lea    rax,[rbp-0x90]
  66bb37:	mov    rdi,rax
  66bb3a:	call   0x44c1a8
  66bb3f:	jmp    0x66bb63
  66bb41:	mov    ebx,edx
  66bb43:	mov    r12,rax
  66bb46:	lea    rax,[rbp-0x81]
  66bb4d:	mov    rdi,rax
  66bb50:	call   0x44c2d8
  66bb55:	mov    rax,r12
  66bb58:	movsxd rdx,ebx
  66bb5b:	mov    rdi,rax
  66bb5e:	call   0x44b828
  66bb63:	lea    rax,[rbp-0x81]
  66bb6a:	mov    rdi,rax
  66bb6d:	call   0x44c2d8
  66bb72:	jmp    0x66bd88
  66bb77:	mov    rax,QWORD PTR [rbp-0xa8]
  66bb7e:	mov    QWORD PTR [rbp-0x28],rax
  66bb82:	mov    rax,QWORD PTR [rbp-0x28]
  66bb86:	mov    rbx,QWORD PTR [rax+0x26]
  66bb8a:	lea    rax,[rbp-0x71]
  66bb8e:	mov    rdi,rax
  66bb91:	call   0x44be68
  66bb96:	mov    rax,QWORD PTR [rbp-0x28]
  66bb9a:	lea    rcx,[rax+0x6]
  66bb9e:	lea    rdx,[rbp-0x71]
  66bba2:	lea    rax,[rbp-0x80]
  66bba6:	mov    rsi,rcx
  66bba9:	mov    rdi,rax
  66bbac:	call   0x44c1c8
  66bbb1:	lea    rax,[rbp-0x80]
  66bbb5:	mov    rdx,rbx
  66bbb8:	mov    rsi,rax
  66bbbb:	mov    rax,QWORD PTR [rip+0x1822906]        # 0x1e8e4c8 ; reloc g_GlobalVariable @ 0x1f67ea0
  66bbc2:	lea    rdi,[rax+0x130a28]
  66bbc9:	call   0xc31266
  66bbce:	jmp    0x66bbe9
  66bbd0:	mov    ebx,edx
  66bbd2:	mov    r12,rax
  66bbd5:	lea    rax,[rbp-0x80]
  66bbd9:	mov    rdi,rax
  66bbdc:	call   0x44c1a8
  66bbe1:	mov    rax,r12
  66bbe4:	movsxd rdx,ebx
  66bbe7:	jmp    0x66bbf7
  66bbe9:	lea    rax,[rbp-0x80]
  66bbed:	mov    rdi,rax
  66bbf0:	call   0x44c1a8
  66bbf5:	jmp    0x66bc16
  66bbf7:	mov    ebx,edx
  66bbf9:	mov    r12,rax
  66bbfc:	lea    rax,[rbp-0x71]
  66bc00:	mov    rdi,rax
  66bc03:	call   0x44c2d8
  66bc08:	mov    rax,r12
  66bc0b:	movsxd rdx,ebx
  66bc0e:	mov    rdi,rax
  66bc11:	call   0x44b828
  66bc16:	lea    rax,[rbp-0x71]
  66bc1a:	mov    rdi,rax
  66bc1d:	call   0x44c2d8
  66bc22:	jmp    0x66bd88
  66bc27:	mov    rax,QWORD PTR [rbp-0xa8]
  66bc2e:	mov    QWORD PTR [rbp-0x20],rax
  66bc32:	mov    rax,QWORD PTR [rbp-0x20]
  66bc36:	mov    rbx,QWORD PTR [rax+0x26]
  66bc3a:	lea    rax,[rbp-0x61]
  66bc3e:	mov    rdi,rax
  66bc41:	call   0x44be68
  66bc46:	mov    rax,QWORD PTR [rbp-0x20]
  66bc4a:	lea    rcx,[rax+0x6]
  66bc4e:	lea    rdx,[rbp-0x61]
  66bc52:	lea    rax,[rbp-0x70]
  66bc56:	mov    rsi,rcx
  66bc59:	mov    rdi,rax
  66bc5c:	call   0x44c1c8
  66bc61:	lea    rax,[rbp-0x70]
  66bc65:	mov    rdx,rbx
  66bc68:	mov    rsi,rax
  66bc6b:	mov    rax,QWORD PTR [rip+0x1822856]        # 0x1e8e4c8 ; reloc g_GlobalVariable @ 0x1f67ea0
  66bc72:	lea    rdi,[rax+0x130a28]
  66bc79:	call   0xc316bc
  66bc7e:	jmp    0x66bc99
  66bc80:	mov    ebx,edx
  66bc82:	mov    r12,rax
  66bc85:	lea    rax,[rbp-0x70]
  66bc89:	mov    rdi,rax
  66bc8c:	call   0x44c1a8
  66bc91:	mov    rax,r12
  66bc94:	movsxd rdx,ebx
  66bc97:	jmp    0x66bca7
  66bc99:	lea    rax,[rbp-0x70]
  66bc9d:	mov    rdi,rax
  66bca0:	call   0x44c1a8
  66bca5:	jmp    0x66bcc6
  66bca7:	mov    ebx,edx
  66bca9:	mov    r12,rax
  66bcac:	lea    rax,[rbp-0x61]
  66bcb0:	mov    rdi,rax
  66bcb3:	call   0x44c2d8
  66bcb8:	mov    rax,r12
  66bcbb:	movsxd rdx,ebx
  66bcbe:	mov    rdi,rax
  66bcc1:	call   0x44b828
  66bcc6:	lea    rax,[rbp-0x61]
  66bcca:	mov    rdi,rax
  66bccd:	call   0x44c2d8
  66bcd2:	jmp    0x66bd88
  66bcd7:	mov    rax,QWORD PTR [rbp-0xa8]
  66bcde:	mov    QWORD PTR [rbp-0x18],rax
  66bce2:	mov    rax,QWORD PTR [rbp-0x18]
  66bce6:	mov    rbx,QWORD PTR [rax+0x26]
  66bcea:	lea    rax,[rbp-0x51]
  66bcee:	mov    rdi,rax
  66bcf1:	call   0x44be68
  66bcf6:	mov    rax,QWORD PTR [rbp-0x18]
  66bcfa:	lea    rcx,[rax+0x6]
  66bcfe:	lea    rdx,[rbp-0x51]
  66bd02:	lea    rax,[rbp-0x60]
  66bd06:	mov    rsi,rcx
  66bd09:	mov    rdi,rax
  66bd0c:	call   0x44c1c8
  66bd11:	lea    rax,[rbp-0x60]
  66bd15:	mov    rdx,rbx
  66bd18:	mov    rsi,rax
  66bd1b:	mov    rax,QWORD PTR [rip+0x18227a6]        # 0x1e8e4c8 ; reloc g_GlobalVariable @ 0x1f67ea0
  66bd22:	lea    rdi,[rax+0x130a28]
  66bd29:	call   0xc31b62
  66bd2e:	jmp    0x66bd49
  66bd30:	mov    ebx,edx
  66bd32:	mov    r12,rax
  66bd35:	lea    rax,[rbp-0x60]
  66bd39:	mov    rdi,rax
  66bd3c:	call   0x44c1a8
  66bd41:	mov    rax,r12
  66bd44:	movsxd rdx,ebx
  66bd47:	jmp    0x66bd57
  66bd49:	lea    rax,[rbp-0x60]
  66bd4d:	mov    rdi,rax
  66bd50:	call   0x44c1a8
  66bd55:	jmp    0x66bd76
  66bd57:	mov    ebx,edx
  66bd59:	mov    r12,rax
  66bd5c:	lea    rax,[rbp-0x51]
  66bd60:	mov    rdi,rax
  66bd63:	call   0x44c2d8
  66bd68:	mov    rax,r12
  66bd6b:	movsxd rdx,ebx
  66bd6e:	mov    rdi,rax
  66bd71:	call   0x44b828
  66bd76:	lea    rax,[rbp-0x51]
  66bd7a:	mov    rdi,rax
  66bd7d:	call   0x44c2d8
  66bd82:	jmp    0x66bd88
  66bd84:	nop
  66bd85:	jmp    0x66bd88
  66bd87:	nop
  66bd88:	add    rsp,0xa0
  66bd8f:	pop    rbx
  66bd90:	pop    r12
  66bd92:	leave
  66bd93:	ret


# ARCHIVE ENTRY: gs-architecture-static-20261003/evidence/network-func-66bd94.asm
; EH range 0x66bd94..0x66be72, symbol KProtocolProcess::C2S_PlayerSelectResult(int, unsigned char*, int)
  66bd94:	push   rbp
  66bd95:	mov    rbp,rsp
  66bd98:	push   rbx
  66bd99:	sub    rsp,0x48
  66bd9d:	mov    QWORD PTR [rbp-0x38],rdi
  66bda1:	mov    DWORD PTR [rbp-0x3c],esi
  66bda4:	mov    QWORD PTR [rbp-0x48],rdx
  66bda8:	mov    DWORD PTR [rbp-0x4c],ecx
  66bdab:	mov    rax,QWORD PTR [rip+0x1822716]        # 0x1e8e4c8 ; reloc g_GlobalVariable @ 0x1f67ea0
  66bdb2:	mov    rax,QWORD PTR [rax+0x12a9e0]
  66bdb9:	mov    edx,DWORD PTR [rbp-0x3c]
  66bdbc:	mov    esi,edx
  66bdbe:	mov    rdi,rax
  66bdc1:	call   0x4d4f3c
  66bdc6:	mov    QWORD PTR [rbp-0x20],rax
  66bdca:	cmp    QWORD PTR [rbp-0x20],0x0
  66bdcf:	je     0x66be6a
  66bdd5:	mov    rax,QWORD PTR [rbp-0x48]
  66bdd9:	mov    QWORD PTR [rbp-0x18],rax
  66bddd:	mov    rax,QWORD PTR [rbp-0x18]
  66bde1:	mov    eax,DWORD PTR [rax+0x9]
  66bde4:	mov    DWORD PTR [rbp-0x24],eax
  66bde7:	mov    rax,QWORD PTR [rbp-0x18]
  66bdeb:	mov    eax,DWORD PTR [rax+0xd]
  66bdee:	mov    DWORD PTR [rbp-0x28],eax
  66bdf1:	mov    rax,QWORD PTR [rbp-0x18]
  66bdf5:	lea    rsi,[rax+0x12]
  66bdf9:	mov    rax,QWORD PTR [rbp-0x18]
  66bdfd:	movzx  eax,BYTE PTR [rax+0x11]
  66be01:	movzx  eax,al
  66be04:	mov    rdx,QWORD PTR [rbp-0x20]
  66be08:	lea    rbx,[rdx+0x910d0]
  66be0f:	lea    rcx,[rbp-0x28]
  66be13:	lea    rdx,[rbp-0x24]
  66be17:	mov    r8,rsi
  66be1a:	mov    esi,eax
  66be1c:	mov    rdi,rbx
  66be1f:	call   0xbcd576
  66be24:	test   eax,eax
  66be26:	setne  al
  66be29:	test   al,al
  66be2b:	je     0x66be6b
  66be2d:	mov    rax,QWORD PTR [rbp-0x18]
  66be31:	lea    rdi,[rax+0x12]
  66be35:	mov    esi,DWORD PTR [rbp-0x28]
  66be38:	mov    ecx,DWORD PTR [rbp-0x24]
  66be3b:	mov    rax,QWORD PTR [rbp-0x18]
  66be3f:	movzx  eax,BYTE PTR [rax+0x11]
  66be43:	movzx  edx,al
  66be46:	mov    rax,QWORD PTR [rbp-0x18]
  66be4a:	mov    eax,DWORD PTR [rax+0x5]
  66be4d:	mov    rbx,QWORD PTR [rbp-0x20]
  66be51:	add    rbx,0x910d0
  66be58:	mov    r9,rdi
  66be5b:	mov    r8d,esi
  66be5e:	mov    esi,eax
  66be60:	mov    rdi,rbx
  66be63:	call   0xbcd398
  66be68:	jmp    0x66be6b
  66be6a:	nop
  66be6b:	add    rsp,0x48
  66be6f:	pop    rbx
  66be70:	leave
  66be71:	ret


# ARCHIVE ENTRY: gs-architecture-static-20261003/evidence/network-func-66be72.asm
; EH range 0x66be72..0x66bf76, symbol KProtocolProcess::C2S_Sync_Require(int, unsigned char*, int)
  66be72:	push   rbp
  66be73:	mov    rbp,rsp
  66be76:	push   rbx
  66be77:	sub    rsp,0x58
  66be7b:	mov    QWORD PTR [rbp-0x48],rdi
  66be7f:	mov    DWORD PTR [rbp-0x4c],esi
  66be82:	mov    QWORD PTR [rbp-0x58],rdx
  66be86:	mov    DWORD PTR [rbp-0x5c],ecx
  66be89:	mov    rax,QWORD PTR [rip+0x1822638]        # 0x1e8e4c8 ; reloc g_GlobalVariable @ 0x1f67ea0
  66be90:	mov    rax,QWORD PTR [rax+0x12a9e0]
  66be97:	mov    edx,DWORD PTR [rbp-0x4c]
  66be9a:	mov    esi,edx
  66be9c:	mov    rdi,rax
  66be9f:	call   0x4d4f3c
  66bea4:	mov    QWORD PTR [rbp-0x38],rax
  66bea8:	cmp    QWORD PTR [rbp-0x38],0x0
  66bead:	je     0x66bf67
  66beb3:	mov    rax,QWORD PTR [rbp-0x58]
  66beb7:	mov    QWORD PTR [rbp-0x30],rax
  66bebb:	mov    rax,QWORD PTR [rbp-0x30]
  66bebf:	mov    eax,DWORD PTR [rax+0x6]
  66bec2:	mov    DWORD PTR [rbp-0x24],eax
  66bec5:	mov    eax,DWORD PTR [rbp-0x24]
  66bec8:	mov    edi,eax
  66beca:	call   0xc3aa1c
  66becf:	mov    QWORD PTR [rbp-0x20],rax
  66bed3:	cmp    QWORD PTR [rbp-0x20],0x0
  66bed8:	je     0x66bf6a
  66bede:	mov    rax,QWORD PTR [rbp-0x38]
  66bee2:	mov    rdi,rax
  66bee5:	call   0x4b9eca
  66beea:	mov    edx,eax
  66beec:	mov    rax,QWORD PTR [rbp-0x20]
  66bef0:	mov    esi,edx
  66bef2:	mov    rdi,rax
  66bef5:	call   0xc3a90c
  66befa:	mov    QWORD PTR [rbp-0x18],rax
  66befe:	cmp    QWORD PTR [rbp-0x18],0x0
  66bf03:	je     0x66bf6d
  66bf05:	mov    rax,QWORD PTR [rbp-0x18]
  66bf09:	mov    rax,QWORD PTR [rax]
  66bf0c:	add    rax,0x18
  66bf10:	mov    rax,QWORD PTR [rax]
  66bf13:	mov    edx,DWORD PTR [rbp-0x5c]
  66bf16:	mov    rcx,QWORD PTR [rbp-0x30]
  66bf1a:	lea    rdi,[rcx+0xe]
  66bf1e:	mov    rcx,QWORD PTR [rbp-0x30]
  66bf22:	mov    ecx,DWORD PTR [rcx+0xa]
  66bf25:	mov    esi,ecx
  66bf27:	mov    rbx,QWORD PTR [rbp-0x18]
  66bf2b:	mov    ecx,edx
  66bf2d:	mov    rdx,rdi
  66bf30:	mov    rdi,rbx
  66bf33:	call   rax
  66bf35:	mov    rax,QWORD PTR [rbp-0x20]
  66bf39:	mov    rax,QWORD PTR [rax]
  66bf3c:	add    rax,0x28
  66bf40:	mov    rax,QWORD PTR [rax]
  66bf43:	mov    edi,DWORD PTR [rbp-0x5c]
  66bf46:	mov    rdx,QWORD PTR [rbp-0x30]
  66bf4a:	lea    rcx,[rdx+0xe]
  66bf4e:	mov    rdx,QWORD PTR [rbp-0x30]
  66bf52:	mov    edx,DWORD PTR [rdx+0xa]
  66bf55:	mov    rsi,QWORD PTR [rbp-0x38]
  66bf59:	mov    rbx,QWORD PTR [rbp-0x20]
  66bf5d:	mov    r8d,edi
  66bf60:	mov    rdi,rbx
  66bf63:	call   rax
  66bf65:	jmp    0x66bf6e
  66bf67:	nop
  66bf68:	jmp    0x66bf6e
  66bf6a:	nop
  66bf6b:	jmp    0x66bf6e
  66bf6d:	nop
  66bf6e:	add    rsp,0x58
  66bf72:	pop    rbx
  66bf73:	leave
  66bf74:	ret
  66bf75:	nop


# ARCHIVE ENTRY: gs-architecture-static-20261003/evidence/network-func-66bf76.asm
; EH range 0x66bf76..0x66c018, symbol KProtocolProcess::C2S_Agent_Require(int, unsigned char*, int)
  66bf76:	push   rbp
  66bf77:	mov    rbp,rsp
  66bf7a:	push   rbx
  66bf7b:	sub    rsp,0x48
  66bf7f:	mov    QWORD PTR [rbp-0x38],rdi
  66bf83:	mov    DWORD PTR [rbp-0x3c],esi
  66bf86:	mov    QWORD PTR [rbp-0x48],rdx
  66bf8a:	mov    DWORD PTR [rbp-0x4c],ecx
  66bf8d:	mov    rax,QWORD PTR [rip+0x1822534]        # 0x1e8e4c8 ; reloc g_GlobalVariable @ 0x1f67ea0
  66bf94:	mov    rax,QWORD PTR [rax+0x12a9e0]
  66bf9b:	mov    edx,DWORD PTR [rbp-0x3c]
  66bf9e:	mov    esi,edx
  66bfa0:	mov    rdi,rax
  66bfa3:	call   0x4d4f3c
  66bfa8:	mov    QWORD PTR [rbp-0x28],rax
  66bfac:	cmp    QWORD PTR [rbp-0x28],0x0
  66bfb1:	je     0x66c00f
  66bfb3:	mov    rax,QWORD PTR [rbp-0x48]
  66bfb7:	mov    QWORD PTR [rbp-0x20],rax
  66bfbb:	mov    rax,QWORD PTR [rbp-0x20]
  66bfbf:	mov    eax,DWORD PTR [rax+0x6]
  66bfc2:	mov    ebx,eax
  66bfc4:	call   0x672995
  66bfc9:	mov    esi,ebx
  66bfcb:	mov    rdi,rax
  66bfce:	call   0x6727a0
  66bfd3:	mov    QWORD PTR [rbp-0x18],rax
  66bfd7:	cmp    QWORD PTR [rbp-0x18],0x0
  66bfdc:	je     0x66c010
  66bfde:	mov    rax,QWORD PTR [rbp-0x18]
  66bfe2:	mov    rax,QWORD PTR [rax]
  66bfe5:	add    rax,0x10
  66bfe9:	mov    rax,QWORD PTR [rax]
  66bfec:	mov    edi,DWORD PTR [rbp-0x4c]
  66bfef:	mov    rdx,QWORD PTR [rbp-0x20]
  66bff3:	lea    rcx,[rdx+0xe]
  66bff7:	mov    rdx,QWORD PTR [rbp-0x20]
  66bffb:	mov    edx,DWORD PTR [rdx+0xa]
  66bffe:	mov    esi,DWORD PTR [rbp-0x3c]
  66c001:	mov    rbx,QWORD PTR [rbp-0x18]
  66c005:	mov    r8d,edi
  66c008:	mov    rdi,rbx
  66c00b:	call   rax
  66c00d:	jmp    0x66c010
  66c00f:	nop
  66c010:	add    rsp,0x48
  66c014:	pop    rbx
  66c015:	leave
  66c016:	ret
  66c017:	nop


# ARCHIVE ENTRY: gs-architecture-static-20261003/evidence/network-func-66c018.asm
; EH range 0x66c018..0x66c09c, symbol KProtocolProcess::C2S_OnNotifyString(int, unsigned char*, int)
  66c018:	push   rbp
  66c019:	mov    rbp,rsp
  66c01c:	push   rbx
  66c01d:	sub    rsp,0x38
  66c021:	mov    QWORD PTR [rbp-0x28],rdi
  66c025:	mov    DWORD PTR [rbp-0x2c],esi
  66c028:	mov    QWORD PTR [rbp-0x38],rdx
  66c02c:	mov    DWORD PTR [rbp-0x3c],ecx
  66c02f:	mov    rax,QWORD PTR [rbp-0x38]
  66c033:	mov    QWORD PTR [rbp-0x20],rax
  66c037:	mov    rax,QWORD PTR [rip+0x182248a]        # 0x1e8e4c8 ; reloc g_GlobalVariable @ 0x1f67ea0
  66c03e:	mov    rax,QWORD PTR [rax+0x12a9e0]
  66c045:	mov    edx,DWORD PTR [rbp-0x2c]
  66c048:	mov    esi,edx
  66c04a:	mov    rdi,rax
  66c04d:	call   0x4d4f3c
  66c052:	mov    QWORD PTR [rbp-0x18],rax
  66c056:	cmp    QWORD PTR [rbp-0x18],0x0
  66c05b:	je     0x66c095
  66c05d:	mov    rax,QWORD PTR [rbp-0x20]
  66c061:	movzx  eax,BYTE PTR [rax+0x1]
  66c065:	movzx  eax,al
  66c068:	test   eax,eax
  66c06a:	jne    0x66c095
  66c06c:	mov    rax,QWORD PTR [rbp-0x20]
  66c070:	lea    rdx,[rax+0x6]
  66c074:	mov    rax,QWORD PTR [rbp-0x20]
  66c078:	mov    eax,DWORD PTR [rax+0x2]
  66c07b:	mov    rcx,QWORD PTR [rbp-0x18]
  66c07f:	lea    rbx,[rcx+0x91158]
  66c086:	mov    ecx,0x1
  66c08b:	mov    esi,eax
  66c08d:	mov    rdi,rbx
  66c090:	call   0xb8c490
  66c095:	add    rsp,0x38
  66c099:	pop    rbx
  66c09a:	leave
  66c09b:	ret


# ARCHIVE ENTRY: gs-architecture-static-20261003/evidence/network-func-66c09c.asm
; EH range 0x66c09c..0x66c106, symbol KProtocolProcess::C2S_FightTeamNotify(int, unsigned char*, int)
  66c09c:	push   rbp
  66c09d:	mov    rbp,rsp
  66c0a0:	push   r12
  66c0a2:	push   rbx
  66c0a3:	sub    rsp,0x30
  66c0a7:	mov    QWORD PTR [rbp-0x28],rdi
  66c0ab:	mov    DWORD PTR [rbp-0x2c],esi
  66c0ae:	mov    QWORD PTR [rbp-0x38],rdx
  66c0b2:	mov    DWORD PTR [rbp-0x3c],ecx
  66c0b5:	mov    rax,QWORD PTR [rip+0x182240c]        # 0x1e8e4c8 ; reloc g_GlobalVariable @ 0x1f67ea0
  66c0bc:	mov    rax,QWORD PTR [rax+0x12a9e0]
  66c0c3:	mov    edx,DWORD PTR [rbp-0x2c]
  66c0c6:	mov    esi,edx
  66c0c8:	mov    rdi,rax
  66c0cb:	call   0x4d4f3c
  66c0d0:	mov    QWORD PTR [rbp-0x18],rax
  66c0d4:	cmp    QWORD PTR [rbp-0x18],0x0
  66c0d9:	je     0x66c0fc
  66c0db:	mov    r12d,DWORD PTR [rbp-0x3c]
  66c0df:	call   0x4ba3d4
  66c0e4:	mov    rdx,QWORD PTR [rbp-0x38]
  66c0e8:	mov    rbx,QWORD PTR [rbp-0x18]
  66c0ec:	mov    ecx,r12d
  66c0ef:	mov    rsi,rbx
  66c0f2:	mov    rdi,rax
  66c0f5:	call   0xc9ec4e
  66c0fa:	jmp    0x66c0fd
  66c0fc:	nop
  66c0fd:	add    rsp,0x30
  66c101:	pop    rbx
  66c102:	pop    r12
  66c104:	leave
  66c105:	ret


# ARCHIVE ENTRY: gs-architecture-static-20261003/evidence/network-func-66c106.asm
; EH range 0x66c106..0x66c28c, symbol KProtocolProcess::C2S_IdentifyLeftPearl(int, unsigned char*, int)
  66c106:	push   rbp
  66c107:	mov    rbp,rsp
  66c10a:	sub    rsp,0x50
  66c10e:	mov    QWORD PTR [rbp-0x38],rdi
  66c112:	mov    DWORD PTR [rbp-0x3c],esi
  66c115:	mov    QWORD PTR [rbp-0x48],rdx
  66c119:	mov    DWORD PTR [rbp-0x4c],ecx
  66c11c:	mov    DWORD PTR [rbp-0x24],0x0
  66c123:	mov    rax,QWORD PTR [rbp-0x48]
  66c127:	mov    QWORD PTR [rbp-0x20],rax
  66c12b:	mov    QWORD PTR [rbp-0x18],0x0
  66c133:	mov    QWORD PTR [rbp-0x10],0x0
  66c13b:	mov    QWORD PTR [rbp-0x8],0x0
  66c143:	cmp    QWORD PTR [rbp-0x20],0x0
  66c148:	je     0x66c27d
  66c14e:	mov    rax,QWORD PTR [rip+0x1822373]        # 0x1e8e4c8 ; reloc g_GlobalVariable @ 0x1f67ea0
  66c155:	mov    rax,QWORD PTR [rax+0x12a9e0]
  66c15c:	mov    edx,DWORD PTR [rbp-0x3c]
  66c15f:	mov    esi,edx
  66c161:	mov    rdi,rax
  66c164:	call   0x4d4f3c
  66c169:	mov    QWORD PTR [rbp-0x10],rax
  66c16d:	cmp    QWORD PTR [rbp-0x10],0x0
  66c172:	je     0x66c280
  66c178:	mov    rax,QWORD PTR [rbp-0x10]
  66c17c:	mov    rdi,rax
  66c17f:	call   0x4e3452
  66c184:	mov    QWORD PTR [rbp-0x18],rax
  66c188:	cmp    QWORD PTR [rbp-0x18],0x0
  66c18d:	je     0x66c283
  66c193:	mov    rax,QWORD PTR [rbp-0x20]
  66c197:	mov    eax,DWORD PTR [rax+0x1]
  66c19a:	mov    rdx,QWORD PTR [rbp-0x10]
  66c19e:	add    rdx,0x3a8
  66c1a5:	mov    esi,eax
  66c1a7:	mov    rdi,rdx
  66c1aa:	call   0x765e16
  66c1af:	mov    DWORD PTR [rbp-0x24],eax
  66c1b2:	cmp    DWORD PTR [rbp-0x24],0x0
  66c1b6:	jle    0x66c286
  66c1bc:	mov    eax,DWORD PTR [rbp-0x24]
  66c1bf:	mov    rcx,QWORD PTR [rbp-0x10]
  66c1c3:	movsxd rdx,eax
  66c1c6:	mov    rax,rdx
  66c1c9:	shl    rax,0x2
  66c1cd:	add    rax,rdx
  66c1d0:	shl    rax,0x2
  66c1d4:	lea    rax,[rcx+rax*1]
  66c1d8:	add    rax,0x640
  66c1de:	mov    eax,DWORD PTR [rax+0x10]
  66c1e1:	mov    DWORD PTR [rbp-0x24],eax
  66c1e4:	lea    rdi,[rip+0xd3f39d]        # 0x13ab588 ; '\\script\\misc\\left_pearl\\left_pearl_identify.lua'
  66c1eb:	call   0xf5680b
  66c1f0:	mov    edx,eax
  66c1f2:	mov    rax,QWORD PTR [rbp-0x10]
  66c1f6:	mov    ecx,DWORD PTR [rbp-0x24]
  66c1f9:	mov    r9d,0x1
  66c1ff:	mov    r8d,ecx
  66c202:	lea    rcx,[rip+0xd3f3af]        # 0x13ab5b8 ; 'IdentifyLeftPearl'
  66c209:	mov    rsi,rax
  66c20c:	mov    rax,QWORD PTR [rip+0x18207d5]        # 0x1e8c9e8 ; reloc g_GlobalFunction @ 0x210aec0
  66c213:	mov    rdi,rax
  66c216:	call   0x4b1dae
  66c21b:	mov    rax,QWORD PTR [rbp-0x18]
  66c21f:	mov    eax,DWORD PTR [rax+0x1110]
  66c225:	mov    DWORD PTR [rbp-0x24],eax
  66c228:	mov    rax,QWORD PTR [rip+0x1822299]        # 0x1e8e4c8 ; reloc g_GlobalVariable @ 0x1f67ea0
  66c22f:	mov    rax,QWORD PTR [rax+0x12a9f8]
  66c236:	mov    edx,DWORD PTR [rbp-0x24]
  66c239:	mov    esi,edx
  66c23b:	mov    rdi,rax
  66c23e:	call   0x4f3e80
  66c243:	mov    QWORD PTR [rbp-0x8],rax
  66c247:	cmp    QWORD PTR [rbp-0x8],0x0
  66c24c:	je     0x66c289
  66c24e:	mov    rax,QWORD PTR [rbp-0x8]
  66c252:	mov    rdi,rax
  66c255:	call   0x4b9eca
  66c25a:	mov    edx,eax
  66c25c:	mov    rax,QWORD PTR [rbp-0x10]
  66c260:	mov    eax,DWORD PTR [rax+0x2fc]
  66c266:	mov    esi,eax
  66c268:	mov    rax,QWORD PTR [rip+0x1820779]        # 0x1e8c9e8 ; reloc g_GlobalFunction @ 0x210aec0
  66c26f:	lea    rdi,[rax+0x2950]
  66c276:	call   0x652d18
  66c27b:	jmp    0x66c28a
  66c27d:	nop
  66c27e:	jmp    0x66c28a
  66c280:	nop
  66c281:	jmp    0x66c28a
  66c283:	nop
  66c284:	jmp    0x66c28a
  66c286:	nop
  66c287:	jmp    0x66c28a
  66c289:	nop
  66c28a:	leave
  66c28b:	ret


# ARCHIVE ENTRY: gs-architecture-static-20261003/evidence/network-func-66c28c.asm
; EH range 0x66c28c..0x66c426, symbol KProtocolProcess::C2S_QuenchLeftPearl(int, unsigned char*, int)
  66c28c:	push   rbp
  66c28d:	mov    rbp,rsp
  66c290:	sub    rsp,0x50
  66c294:	mov    QWORD PTR [rbp-0x38],rdi
  66c298:	mov    DWORD PTR [rbp-0x3c],esi
  66c29b:	mov    QWORD PTR [rbp-0x48],rdx
  66c29f:	mov    DWORD PTR [rbp-0x4c],ecx
  66c2a2:	mov    DWORD PTR [rbp-0x28],0x0
  66c2a9:	mov    DWORD PTR [rbp-0x24],0x0
  66c2b0:	mov    rax,QWORD PTR [rbp-0x48]
  66c2b4:	mov    QWORD PTR [rbp-0x20],rax
  66c2b8:	mov    QWORD PTR [rbp-0x18],0x0
  66c2c0:	mov    QWORD PTR [rbp-0x10],0x0
  66c2c8:	mov    QWORD PTR [rbp-0x8],0x0
  66c2d0:	cmp    QWORD PTR [rbp-0x20],0x0
  66c2d5:	je     0x66c414
  66c2db:	mov    rax,QWORD PTR [rip+0x18221e6]        # 0x1e8e4c8 ; reloc g_GlobalVariable @ 0x1f67ea0
  66c2e2:	mov    rax,QWORD PTR [rax+0x12a9e0]
  66c2e9:	mov    edx,DWORD PTR [rbp-0x3c]
  66c2ec:	mov    esi,edx
  66c2ee:	mov    rdi,rax
  66c2f1:	call   0x4d4f3c
  66c2f6:	mov    QWORD PTR [rbp-0x10],rax
  66c2fa:	cmp    QWORD PTR [rbp-0x10],0x0
  66c2ff:	je     0x66c417
  66c305:	mov    rax,QWORD PTR [rbp-0x10]
  66c309:	mov    rdi,rax
  66c30c:	call   0x4e3452
  66c311:	mov    QWORD PTR [rbp-0x18],rax
  66c315:	cmp    QWORD PTR [rbp-0x18],0x0
  66c31a:	je     0x66c41a
  66c320:	mov    rax,QWORD PTR [rbp-0x20]
  66c324:	mov    eax,DWORD PTR [rax+0x1]
  66c327:	mov    rdx,QWORD PTR [rbp-0x10]
  66c32b:	add    rdx,0x3a8
  66c332:	mov    esi,eax
  66c334:	mov    rdi,rdx
  66c337:	call   0x765e16
  66c33c:	mov    DWORD PTR [rbp-0x28],eax
  66c33f:	cmp    DWORD PTR [rbp-0x28],0x0
  66c343:	jle    0x66c41d
  66c349:	mov    eax,DWORD PTR [rbp-0x28]
  66c34c:	mov    rcx,QWORD PTR [rbp-0x10]
  66c350:	movsxd rdx,eax
  66c353:	mov    rax,rdx
  66c356:	shl    rax,0x2
  66c35a:	add    rax,rdx
  66c35d:	shl    rax,0x2
  66c361:	lea    rax,[rcx+rax*1]
  66c365:	add    rax,0x640
  66c36b:	mov    eax,DWORD PTR [rax+0x10]
  66c36e:	mov    DWORD PTR [rbp-0x28],eax
  66c371:	mov    rax,QWORD PTR [rip+0x1822150]        # 0x1e8e4c8 ; reloc g_GlobalVariable @ 0x1f67ea0
  66c378:	mov    rax,QWORD PTR [rax+0x12a9f8]
  66c37f:	mov    edx,DWORD PTR [rbp-0x28]
  66c382:	mov    esi,edx
  66c384:	mov    rdi,rax
  66c387:	call   0x4f3e80
  66c38c:	mov    QWORD PTR [rbp-0x8],rax
  66c390:	cmp    QWORD PTR [rbp-0x8],0x0
  66c395:	je     0x66c420
  66c39b:	lea    rdi,[rip+0xd3f22e]        # 0x13ab5d0 ; '\\script\\misc\\left_pearl\\left_pearl.lua'
  66c3a2:	call   0xf5680b
  66c3a7:	mov    edx,eax
  66c3a9:	mov    rax,QWORD PTR [rbp-0x10]
  66c3ad:	mov    ecx,DWORD PTR [rbp-0x28]
  66c3b0:	mov    r9d,0x1
  66c3b6:	mov    r8d,ecx
  66c3b9:	lea    rcx,[rip+0xd3f237]        # 0x13ab5f7 ; 'QuenchLeftPearl'
  66c3c0:	mov    rsi,rax
  66c3c3:	mov    rax,QWORD PTR [rip+0x182061e]        # 0x1e8c9e8 ; reloc g_GlobalFunction @ 0x210aec0
  66c3ca:	mov    rdi,rax
  66c3cd:	call   0x4b1dae
  66c3d2:	mov    rax,QWORD PTR [rbp-0x18]
  66c3d6:	mov    eax,DWORD PTR [rax+0x1110]
  66c3dc:	mov    DWORD PTR [rbp-0x24],eax
  66c3df:	cmp    DWORD PTR [rbp-0x24],0x0
  66c3e3:	je     0x66c423
  66c3e5:	mov    rax,QWORD PTR [rbp-0x8]
  66c3e9:	mov    rdi,rax
  66c3ec:	call   0x4b9eca
  66c3f1:	mov    edx,eax
  66c3f3:	mov    rax,QWORD PTR [rbp-0x10]
  66c3f7:	mov    eax,DWORD PTR [rax+0x2fc]
  66c3fd:	mov    esi,eax
  66c3ff:	mov    rax,QWORD PTR [rip+0x18205e2]        # 0x1e8c9e8 ; reloc g_GlobalFunction @ 0x210aec0
  66c406:	lea    rdi,[rax+0x2950]
  66c40d:	call   0x652d98
  66c412:	jmp    0x66c424
  66c414:	nop
  66c415:	jmp    0x66c424
  66c417:	nop
  66c418:	jmp    0x66c424
  66c41a:	nop
  66c41b:	jmp    0x66c424
  66c41d:	nop
  66c41e:	jmp    0x66c424
  66c420:	nop
  66c421:	jmp    0x66c424
  66c423:	nop
  66c424:	leave
  66c425:	ret


# ARCHIVE ENTRY: gs-architecture-static-20261003/evidence/network-func-66c426.asm
; EH range 0x66c426..0x66c5be, symbol KProtocolProcess::C2S_DisassembleLeftPearl(int, unsigned char*, int)
  66c426:	push   rbp
  66c427:	mov    rbp,rsp
  66c42a:	sub    rsp,0x50
  66c42e:	mov    QWORD PTR [rbp-0x38],rdi
  66c432:	mov    DWORD PTR [rbp-0x3c],esi
  66c435:	mov    QWORD PTR [rbp-0x48],rdx
  66c439:	mov    DWORD PTR [rbp-0x4c],ecx
  66c43c:	mov    DWORD PTR [rbp-0x30],0x0
  66c443:	mov    DWORD PTR [rbp-0x2c],0x0
  66c44a:	mov    QWORD PTR [rbp-0x28],0x0
  66c452:	mov    QWORD PTR [rbp-0x20],0x0
  66c45a:	mov    QWORD PTR [rbp-0x18],0x0
  66c462:	mov    rax,QWORD PTR [rbp-0x48]
  66c466:	mov    QWORD PTR [rbp-0x10],rax
  66c46a:	cmp    QWORD PTR [rbp-0x10],0x0
  66c46f:	je     0x66c5b2
  66c475:	mov    rax,QWORD PTR [rip+0x182204c]        # 0x1e8e4c8 ; reloc g_GlobalVariable @ 0x1f67ea0
  66c47c:	mov    rax,QWORD PTR [rax+0x12a9e0]
  66c483:	mov    edx,DWORD PTR [rbp-0x3c]
  66c486:	mov    esi,edx
  66c488:	mov    rdi,rax
  66c48b:	call   0x4d4f3c
  66c490:	mov    QWORD PTR [rbp-0x20],rax
  66c494:	cmp    QWORD PTR [rbp-0x20],0x0
  66c499:	je     0x66c5b5
  66c49f:	mov    rax,QWORD PTR [rbp-0x20]
  66c4a3:	mov    rdi,rax
  66c4a6:	call   0x4e3452
  66c4ab:	mov    QWORD PTR [rbp-0x28],rax
  66c4af:	cmp    QWORD PTR [rbp-0x28],0x0
  66c4b4:	je     0x66c5b8
  66c4ba:	mov    DWORD PTR [rbp-0x4],0x0
  66c4c1:	jmp    0x66c571
  66c4c6:	mov    edx,DWORD PTR [rbp-0x4]
  66c4c9:	mov    rax,QWORD PTR [rbp-0x10]
  66c4cd:	movsxd rdx,edx
  66c4d0:	mov    eax,DWORD PTR [rax+rdx*4+0x9]
  66c4d4:	mov    rdx,QWORD PTR [rbp-0x20]
  66c4d8:	add    rdx,0x3a8
  66c4df:	mov    esi,eax
  66c4e1:	mov    rdi,rdx
  66c4e4:	call   0x765e16
  66c4e9:	mov    DWORD PTR [rbp-0x30],eax
  66c4ec:	cmp    DWORD PTR [rbp-0x30],0x0
  66c4f0:	jle    0x66c5bb
  66c4f6:	mov    eax,DWORD PTR [rbp-0x30]
  66c4f9:	mov    rcx,QWORD PTR [rbp-0x20]
  66c4fd:	movsxd rdx,eax
  66c500:	mov    rax,rdx
  66c503:	shl    rax,0x2
  66c507:	add    rax,rdx
  66c50a:	shl    rax,0x2
  66c50e:	lea    rax,[rcx+rax*1]
  66c512:	add    rax,0x640
  66c518:	mov    eax,DWORD PTR [rax+0x10]
  66c51b:	mov    DWORD PTR [rbp-0x30],eax
  66c51e:	cmp    DWORD PTR [rbp-0x30],0x0
  66c522:	jle    0x66c58a
  66c524:	lea    rdi,[rip+0xd3f0a5]        # 0x13ab5d0 ; '\\script\\misc\\left_pearl\\left_pearl.lua'
  66c52b:	call   0xf5680b
  66c530:	mov    edx,eax
  66c532:	mov    rax,QWORD PTR [rbp-0x20]
  66c536:	mov    ecx,DWORD PTR [rbp-0x30]
  66c539:	mov    r9d,0x1
  66c53f:	mov    r8d,ecx
  66c542:	lea    rcx,[rip+0xd3f0be]        # 0x13ab607 ; 'DisassembleLeftPearl'
  66c549:	mov    rsi,rax
  66c54c:	mov    rax,QWORD PTR [rip+0x1820495]        # 0x1e8c9e8 ; reloc g_GlobalFunction @ 0x210aec0
  66c553:	mov    rdi,rax
  66c556:	call   0x4b1dae
  66c55b:	mov    rax,QWORD PTR [rbp-0x28]
  66c55f:	mov    eax,DWORD PTR [rax+0x1110]
  66c565:	test   eax,eax
  66c567:	je     0x66c58d
  66c569:	add    DWORD PTR [rbp-0x2c],0x1
  66c56d:	add    DWORD PTR [rbp-0x4],0x1
  66c571:	mov    edx,DWORD PTR [rbp-0x4]
  66c574:	mov    rax,QWORD PTR [rbp-0x10]
  66c578:	mov    eax,DWORD PTR [rax+0x5]
  66c57b:	cmp    edx,eax
  66c57d:	setb   al
  66c580:	test   al,al
  66c582:	jne    0x66c4c6
  66c588:	jmp    0x66c58e
  66c58a:	nop
  66c58b:	jmp    0x66c58e
  66c58d:	nop
  66c58e:	mov    rax,QWORD PTR [rbp-0x20]
  66c592:	mov    eax,DWORD PTR [rax+0x2fc]
  66c598:	mov    edx,DWORD PTR [rbp-0x2c]
  66c59b:	mov    esi,eax
  66c59d:	mov    rax,QWORD PTR [rip+0x1820444]        # 0x1e8c9e8 ; reloc g_GlobalFunction @ 0x210aec0
  66c5a4:	lea    rdi,[rax+0x2950]
  66c5ab:	call   0x652e18
  66c5b0:	jmp    0x66c5bc
  66c5b2:	nop
  66c5b3:	jmp    0x66c5bc
  66c5b5:	nop
  66c5b6:	jmp    0x66c5bc
  66c5b8:	nop
  66c5b9:	jmp    0x66c5bc
  66c5bb:	nop
  66c5bc:	leave
  66c5bd:	ret


# ARCHIVE ENTRY: gs-architecture-static-20261003/evidence/network-func-66c5be.asm
; EH range 0x66c5be..0x66c6c4, symbol KProtocolProcess::C2S_ActCDKGetAward(int, unsigned char*, int)
  66c5be:	push   rbp
  66c5bf:	mov    rbp,rsp
  66c5c2:	push   rbx
  66c5c3:	sub    rsp,0x58
  66c5c7:	mov    QWORD PTR [rbp-0x48],rdi
  66c5cb:	mov    DWORD PTR [rbp-0x4c],esi
  66c5ce:	mov    QWORD PTR [rbp-0x58],rdx
  66c5d2:	mov    DWORD PTR [rbp-0x5c],ecx
  66c5d5:	mov    DWORD PTR [rbp-0x2c],0x0
  66c5dc:	mov    rax,QWORD PTR [rbp-0x58]
  66c5e0:	mov    QWORD PTR [rbp-0x28],rax
  66c5e4:	mov    QWORD PTR [rbp-0x20],0x0
  66c5ec:	mov    QWORD PTR [rbp-0x18],0x0
  66c5f4:	cmp    QWORD PTR [rbp-0x28],0x0
  66c5f9:	je     0x66c6b5
  66c5ff:	mov    rax,QWORD PTR [rip+0x1821ec2]        # 0x1e8e4c8 ; reloc g_GlobalVariable @ 0x1f67ea0
  66c606:	mov    rax,QWORD PTR [rax+0x12a9e0]
  66c60d:	mov    edx,DWORD PTR [rbp-0x4c]
  66c610:	mov    esi,edx
  66c612:	mov    rdi,rax
  66c615:	call   0x4d4f3c
  66c61a:	mov    QWORD PTR [rbp-0x18],rax
  66c61e:	cmp    QWORD PTR [rbp-0x18],0x0
  66c623:	je     0x66c6b8
  66c629:	mov    rax,QWORD PTR [rbp-0x18]
  66c62d:	mov    rdi,rax
  66c630:	call   0x4e3452
  66c635:	mov    QWORD PTR [rbp-0x20],rax
  66c639:	cmp    QWORD PTR [rbp-0x20],0x0
  66c63e:	je     0x66c6bb
  66c640:	mov    rax,QWORD PTR [rbp-0x28]
  66c644:	mov    eax,DWORD PTR [rax+0x1]
  66c647:	mov    ebx,eax
  66c649:	lea    rdi,[rip+0xd3ea18]        # 0x13ab068 ; '\\script\\function\\cdkey\\ck_head.lua'
  66c650:	call   0xf5680b
  66c655:	mov    edx,eax
  66c657:	mov    rax,QWORD PTR [rbp-0x18]
  66c65b:	mov    r9d,0x1
  66c661:	mov    r8d,ebx
  66c664:	lea    rcx,[rip+0xd3efb1]        # 0x13ab61c ; 'ck_GetTaskAwardByUI'
  66c66b:	mov    rsi,rax
  66c66e:	mov    rax,QWORD PTR [rip+0x1820373]        # 0x1e8c9e8 ; reloc g_GlobalFunction @ 0x210aec0
  66c675:	mov    rdi,rax
  66c678:	call   0x4b1dae
  66c67d:	mov    rax,QWORD PTR [rbp-0x20]
  66c681:	mov    eax,DWORD PTR [rax+0x1110]
  66c687:	mov    DWORD PTR [rbp-0x2c],eax
  66c68a:	mov    rax,QWORD PTR [rbp-0x28]
  66c68e:	mov    edx,DWORD PTR [rax+0x1]
  66c691:	mov    rax,QWORD PTR [rbp-0x18]
  66c695:	mov    eax,DWORD PTR [rax+0x2fc]
  66c69b:	mov    ecx,DWORD PTR [rbp-0x2c]
  66c69e:	mov    esi,eax
  66c6a0:	mov    rax,QWORD PTR [rip+0x1820341]        # 0x1e8c9e8 ; reloc g_GlobalFunction @ 0x210aec0
  66c6a7:	lea    rdi,[rax+0x2950]
  66c6ae:	call   0x652c1c
  66c6b3:	jmp    0x66c6bc
  66c6b5:	nop
  66c6b6:	jmp    0x66c6bc
  66c6b8:	nop
  66c6b9:	jmp    0x66c6bc
  66c6bb:	nop
  66c6bc:	add    rsp,0x58
  66c6c0:	pop    rbx
  66c6c1:	leave
  66c6c2:	ret
  66c6c3:	nop


# ARCHIVE ENTRY: gs-architecture-static-20261003/evidence/network-func-66c6c4.asm
; EH range 0x66c6c4..0x66c79b, symbol KProtocolProcess::C2S_ActiveCode(int, unsigned char*, int)
  66c6c4:	push   rbp
  66c6c5:	mov    rbp,rsp
  66c6c8:	push   rbx
  66c6c9:	sub    rsp,0x58
  66c6cd:	mov    QWORD PTR [rbp-0x38],rdi
  66c6d1:	mov    DWORD PTR [rbp-0x3c],esi
  66c6d4:	mov    QWORD PTR [rbp-0x48],rdx
  66c6d8:	mov    DWORD PTR [rbp-0x4c],ecx
  66c6db:	mov    DWORD PTR [rbp-0x2c],0x0
  66c6e2:	mov    rax,QWORD PTR [rbp-0x48]
  66c6e6:	mov    QWORD PTR [rbp-0x28],rax
  66c6ea:	mov    QWORD PTR [rbp-0x20],0x0
  66c6f2:	mov    QWORD PTR [rbp-0x18],0x0
  66c6fa:	cmp    QWORD PTR [rbp-0x28],0x0
  66c6ff:	je     0x66c78d
  66c705:	mov    rax,QWORD PTR [rip+0x1821dbc]        # 0x1e8e4c8 ; reloc g_GlobalVariable @ 0x1f67ea0
  66c70c:	mov    rax,QWORD PTR [rax+0x12a9e0]
  66c713:	mov    edx,DWORD PTR [rbp-0x3c]
  66c716:	mov    esi,edx
  66c718:	mov    rdi,rax
  66c71b:	call   0x4d4f3c
  66c720:	mov    QWORD PTR [rbp-0x18],rax
  66c724:	cmp    QWORD PTR [rbp-0x18],0x0
  66c729:	je     0x66c790
  66c72b:	mov    rax,QWORD PTR [rbp-0x18]
  66c72f:	mov    rdi,rax
  66c732:	call   0x4e3452
  66c737:	mov    QWORD PTR [rbp-0x20],rax
  66c73b:	cmp    QWORD PTR [rbp-0x20],0x0
  66c740:	je     0x66c793
  66c742:	mov    rax,QWORD PTR [rbp-0x28]
  66c746:	lea    rbx,[rax+0x1]
  66c74a:	lea    rdi,[rip+0xd3e1c7]        # 0x13aa918 ; '\\script\\function\\invite_code\\ic_head.lua'
  66c751:	call   0xf5680b
  66c756:	mov    edx,eax
  66c758:	mov    rax,QWORD PTR [rbp-0x18]
  66c75c:	mov    QWORD PTR [rsp],rbx
  66c760:	lea    r9,[rip+0xd3eec9]        # 0x13ab630 ; 's'
  66c767:	mov    r8d,0x0
  66c76d:	lea    rcx,[rip+0xd3eebe]        # 0x13ab632 ; 'ic_ActInviteCode_Acfs'
  66c774:	mov    rsi,rax
  66c777:	mov    rax,QWORD PTR [rip+0x182026a]        # 0x1e8c9e8 ; reloc g_GlobalFunction @ 0x210aec0
  66c77e:	mov    rdi,rax
  66c781:	mov    eax,0x0
  66c786:	call   0x4b223a
  66c78b:	jmp    0x66c794
  66c78d:	nop
  66c78e:	jmp    0x66c794
  66c790:	nop
  66c791:	jmp    0x66c794
  66c793:	nop
  66c794:	add    rsp,0x58
  66c798:	pop    rbx
  66c799:	leave
  66c79a:	ret


# ARCHIVE ENTRY: gs-architecture-static-20261003/evidence/network-func-674fc0.asm
; EH range 0x674fc0..0x675074, symbol unnamed
  674fc0:	push   rbp
  674fc1:	mov    rbp,rsp
  674fc4:	sub    rsp,0x20
  674fc8:	mov    QWORD PTR [rbp-0x8],rdi
  674fcc:	mov    DWORD PTR [rbp-0xc],esi
  674fcf:	mov    QWORD PTR [rbp-0x18],rdx
  674fd3:	mov    DWORD PTR [rbp-0x1c],ecx
  674fd6:	mov    DWORD PTR [rbp-0x20],r8d
  674fda:	cmp    DWORD PTR [rbp-0x20],0x0
  674fde:	je     0x67502a
  674fe0:	mov    rax,QWORD PTR [rip+0x18194e1]        # 0x1e8e4c8 ; reloc g_GlobalVariable @ 0x1f67ea0
  674fe7:	mov    rax,QWORD PTR [rax+0x1307a8]
  674fee:	mov    edx,DWORD PTR [rbp-0xc]
  674ff1:	mov    esi,edx
  674ff3:	mov    rdi,rax
  674ff6:	call   0x4d53e0
  674ffb:	mov    ecx,DWORD PTR [rbp-0x1c]
  674ffe:	mov    rdx,QWORD PTR [rbp-0x18]
  675002:	mov    r8d,ecx
  675005:	mov    rcx,rdx
  675008:	mov    rdx,rax
  67500b:	mov    rax,QWORD PTR [rip+0x1816b66]        # 0x1e8bb78 ; reloc g_ProtocolProcess @ 0x2669340
  675012:	mov    rsi,rax
  675015:	mov    rax,QWORD PTR [rip+0x18179cc]        # 0x1e8c9e8 ; reloc g_GlobalFunction @ 0x210aec0
  67501c:	lea    rdi,[rax+0x2950]
  675023:	call   0x64863a
  675028:	jmp    0x675072
  67502a:	mov    rax,QWORD PTR [rip+0x1819497]        # 0x1e8e4c8 ; reloc g_GlobalVariable @ 0x1f67ea0
  675031:	mov    rax,QWORD PTR [rax+0x12a9e0]
  675038:	mov    edx,DWORD PTR [rbp-0xc]
  67503b:	mov    esi,edx
  67503d:	mov    rdi,rax
  675040:	call   0x4d4f3c
  675045:	mov    ecx,DWORD PTR [rbp-0x1c]
  675048:	mov    rdx,QWORD PTR [rbp-0x18]
  67504c:	mov    r8d,ecx
  67504f:	mov    rcx,rdx
  675052:	mov    rdx,rax
  675055:	mov    rax,QWORD PTR [rip+0x1816b1c]        # 0x1e8bb78 ; reloc g_ProtocolProcess @ 0x2669340
  67505c:	mov    rsi,rax
  67505f:	mov    rax,QWORD PTR [rip+0x1817982]        # 0x1e8c9e8 ; reloc g_GlobalFunction @ 0x210aec0
  675066:	lea    rdi,[rax+0x2950]
  67506d:	call   0x64863a
  675072:	leave
  675073:	ret


# ARCHIVE ENTRY: gs-architecture-static-20261003/evidence/network-func-675074.asm
; EH range 0x675074..0x6750ca, symbol unnamed
  675074:	push   rbp
  675075:	mov    rbp,rsp
  675078:	push   rbx
  675079:	sub    rsp,0x48
  67507d:	mov    QWORD PTR [rbp-0x18],rdi
  675081:	mov    QWORD PTR [rbp-0x20],rsi
  675085:	mov    DWORD PTR [rbp-0x24],edx
  675088:	mov    DWORD PTR [rbp-0x28],ecx
  67508b:	mov    DWORD PTR [rbp-0x2c],r8d
  67508f:	mov    QWORD PTR [rbp-0x38],r9
  675093:	mov    rdi,QWORD PTR [rbp-0x38]
  675097:	mov    esi,DWORD PTR [rbp-0x2c]
  67509a:	mov    ecx,DWORD PTR [rbp-0x28]
  67509d:	mov    edx,DWORD PTR [rbp-0x24]
  6750a0:	mov    rax,QWORD PTR [rbp-0x20]
  6750a4:	mov    ebx,DWORD PTR [rbp+0x10]
  6750a7:	mov    DWORD PTR [rsp],ebx
  6750aa:	mov    r9,rdi
  6750ad:	mov    r8d,esi
  6750b0:	mov    rsi,rax
  6750b3:	mov    rax,QWORD PTR [rip+0x18168be]        # 0x1e8b978 ; reloc g_NewProtocolProcess @ 0x2648aa0
  6750ba:	mov    rdi,rax
  6750bd:	call   0x65a81e
  6750c2:	add    rsp,0x48
  6750c6:	pop    rbx
  6750c7:	leave
  6750c8:	ret
  6750c9:	nop


# ARCHIVE ENTRY: gs-architecture-static-20261003/evidence/network-func-67b834.asm
; EH range 0x67b834..0x67b924, symbol unnamed
  67b834:	push   rbp
  67b835:	mov    rbp,rsp
  67b838:	push   rbx
  67b839:	sub    rsp,0x38
  67b83d:	mov    QWORD PTR [rbp-0x28],rdi
  67b841:	mov    QWORD PTR [rbp-0x30],rsi
  67b845:	mov    DWORD PTR [rbp-0x34],edx
  67b848:	mov    rax,QWORD PTR [rbp-0x30]
  67b84c:	movzx  eax,BYTE PTR [rax]
  67b84f:	mov    BYTE PTR [rbp-0x11],al
  67b852:	cmp    BYTE PTR [rbp-0x11],0x73
  67b856:	ja     0x67b85e
  67b858:	cmp    BYTE PTR [rbp-0x11],0x1f
  67b85c:	ja     0x67b879
  67b85e:	lea    rdi,[rip+0xd322eb]        # 0x13adb50 ; '[error]NetServer:Invalid Protocol!'
  67b865:	mov    eax,0x0
  67b86a:	call   0xf5ef64
  67b86f:	mov    eax,0x0
  67b874:	jmp    0x67b91c
  67b879:	movzx  eax,BYTE PTR [rbp-0x11]
  67b87d:	lea    edx,[rax-0x1f]
  67b880:	mov    rax,QWORD PTR [rip+0x1812689]        # 0x1e8df10 ; reloc g_nProtocolSize @ 0x1e98620
  67b887:	movsxd rdx,edx
  67b88a:	mov    eax,DWORD PTR [rax+rdx*4]
  67b88d:	cmp    eax,0xffffffff
  67b890:	jne    0x67b8a6
  67b892:	mov    rax,QWORD PTR [rbp-0x30]
  67b896:	add    rax,0x1
  67b89a:	movzx  eax,WORD PTR [rax]
  67b89d:	add    eax,0x1
  67b8a0:	mov    WORD PTR [rbp-0x14],ax
  67b8a4:	jmp    0x67b8be
  67b8a6:	movzx  eax,BYTE PTR [rbp-0x11]
  67b8aa:	lea    edx,[rax-0x1f]
  67b8ad:	mov    rax,QWORD PTR [rip+0x181265c]        # 0x1e8df10 ; reloc g_nProtocolSize @ 0x1e98620
  67b8b4:	movsxd rdx,edx
  67b8b7:	mov    eax,DWORD PTR [rax+rdx*4]
  67b8ba:	mov    WORD PTR [rbp-0x14],ax
  67b8be:	movzx  eax,WORD PTR [rbp-0x14]
  67b8c2:	cmp    eax,DWORD PTR [rbp-0x34]
  67b8c5:	je     0x67b917
  67b8c7:	mov    rax,QWORD PTR [rip+0x18118f2]        # 0x1e8d1c0 ; reloc g_strTable @ 0x49043e0
  67b8ce:	lea    rax,[rax+0x35c00]
  67b8d5:	mov    rdi,rax
  67b8d8:	mov    eax,0x0
  67b8dd:	call   0xf5ef64
  67b8e2:	movzx  ecx,WORD PTR [rbp-0x14]
  67b8e6:	movzx  edx,BYTE PTR [rbp-0x11]
  67b8ea:	mov    rax,QWORD PTR [rip+0x18118cf]        # 0x1e8d1c0 ; reloc g_strTable @ 0x49043e0
  67b8f1:	lea    rax,[rax+0x35d00]
  67b8f8:	mov    ebx,DWORD PTR [rbp-0x34]
  67b8fb:	mov    r8d,ebx
  67b8fe:	mov    rsi,rax
  67b901:	mov    edi,0x1
  67b906:	mov    eax,0x0
  67b90b:	call   0x8d5b38
  67b910:	mov    eax,0x0
  67b915:	jmp    0x67b91c
  67b917:	mov    eax,0x1
  67b91c:	add    rsp,0x38
  67b920:	pop    rbx
  67b921:	leave
  67b922:	ret
  67b923:	nop


# ARCHIVE ENTRY: gs-architecture-static-20261003/evidence/network-func-67b924.asm
; EH range 0x67b924..0x67b9ec, symbol unnamed
  67b924:	push   rbp
  67b925:	mov    rbp,rsp
  67b928:	push   rbx
  67b929:	sub    rsp,0x48
  67b92d:	mov    QWORD PTR [rbp-0x28],rdi
  67b931:	mov    DWORD PTR [rbp-0x2c],esi
  67b934:	mov    QWORD PTR [rbp-0x38],rdx
  67b938:	mov    DWORD PTR [rbp-0x3c],ecx
  67b93b:	mov    QWORD PTR [rbp-0x48],r8
  67b93f:	mov    QWORD PTR [rbp-0x50],r9
  67b943:	mov    ebx,DWORD PTR [rbp-0x3c]
  67b946:	mov    rax,QWORD PTR [rbp-0x38]
  67b94a:	mov    rdx,QWORD PTR [rax]
  67b94d:	mov    rcx,QWORD PTR [rax+0x8]
  67b951:	mov    eax,DWORD PTR [rbp-0x2c]
  67b954:	mov    r8d,ebx
  67b957:	mov    esi,eax
  67b959:	mov    rax,QWORD PTR [rip+0x1811088]        # 0x1e8c9e8 ; reloc g_GlobalFunction @ 0x210aec0
  67b960:	lea    rdi,[rax+0x2950]
  67b967:	call   0x6487b8
  67b96c:	mov    DWORD PTR [rbp-0x1c],eax
  67b96f:	cmp    DWORD PTR [rbp-0x1c],0x0
  67b973:	jle    0x67b9df
  67b975:	cmp    QWORD PTR [rbp-0x48],0x0
  67b97a:	je     0x67b9c5
  67b97c:	mov    rax,QWORD PTR [rip+0x1812b45]        # 0x1e8e4c8 ; reloc g_GlobalVariable @ 0x1f67ea0
  67b983:	mov    rax,QWORD PTR [rax+0x12a9e0]
  67b98a:	mov    edx,DWORD PTR [rbp-0x1c]
  67b98d:	mov    esi,edx
  67b98f:	mov    rdi,rax
  67b992:	call   0x4d4f3c
  67b997:	mov    QWORD PTR [rbp-0x18],rax
  67b99b:	mov    rax,QWORD PTR [rbp-0x18]
  67b99f:	mov    edx,DWORD PTR [rax+0x198]
  67b9a5:	mov    rax,QWORD PTR [rbp-0x48]
  67b9a9:	mov    DWORD PTR [rax],edx
  67b9ab:	mov    rax,QWORD PTR [rbp-0x18]
  67b9af:	lea    rdx,[rax+0x350]
  67b9b6:	mov    rax,QWORD PTR [rbp-0x50]
  67b9ba:	mov    rsi,rax
  67b9bd:	mov    rdi,rdx
  67b9c0:	call   0x44ba08
  67b9c5:	mov    eax,DWORD PTR [rbp-0x1c]
  67b9c8:	mov    esi,eax
  67b9ca:	mov    rax,QWORD PTR [rip+0x1812af7]        # 0x1e8e4c8 ; reloc g_GlobalVariable @ 0x1f67ea0
  67b9d1:	lea    rdi,[rax+0x28]
  67b9d5:	call   0x4cbdba
  67b9da:	mov    eax,DWORD PTR [rbp-0x1c]
  67b9dd:	jmp    0x67b9e4
  67b9df:	mov    eax,0x0
  67b9e4:	add    rsp,0x48
  67b9e8:	pop    rbx
  67b9e9:	leave
  67b9ea:	ret
  67b9eb:	nop


# ARCHIVE ENTRY: gs-architecture-static-20261003/evidence/network-init-dispatch.asm

gs-combat-static-20261003/derived/SO2GameSvrD.unpacked.elf:     file format binary


Disassembly of section .data:

0000000000662000 <.data+0x262000>:
  662000:	or     BYTE PTR [rax],al
  662002:	add    bl,ch
  662004:	(bad)
  662005:	mov    ebx,edx
  662007:	mov    r12,rax
  66200a:	lea    rax,[rbp-0x11]
  66200e:	mov    rdi,rax
  662011:	call   0x6627e6
  662016:	mov    rax,r12
  662019:	movsxd rdx,ebx
  66201c:	mov    rdi,rax
  66201f:	call   0x44b828
  662024:	lea    rax,[rbp-0x11]
  662028:	mov    rdi,rax
  66202b:	call   0x6627e6
  662030:	mov    rdx,QWORD PTR [rbp-0x30]
  662034:	mov    rax,QWORD PTR [rbp-0x28]
  662038:	mov    rsi,rdx
  66203b:	mov    rdi,rax
  66203e:	call   0x662828
  662043:	add    rsp,0x20
  662047:	pop    rbx
  662048:	pop    r12
  66204a:	leave
  66204b:	ret
  66204c:	push   rbp
  66204d:	mov    rbp,rsp
  662050:	push   r12
  662052:	push   rbx
  662053:	sub    rsp,0x10
  662057:	mov    QWORD PTR [rbp-0x18],rdi
  66205b:	mov    QWORD PTR [rbp-0x20],rsi
  66205f:	mov    rax,QWORD PTR [rbp-0x18]
  662063:	mov    rdi,rax
  662066:	call   0x662852
  66206b:	mov    r12,rax
  66206e:	mov    rax,QWORD PTR [rbp-0x18]
  662072:	mov    rdi,rax
  662075:	call   0x661b8e
  66207a:	mov    rbx,rax
  66207d:	mov    rdx,QWORD PTR [rbp-0x20]
  662081:	mov    rax,QWORD PTR [rbp-0x18]
  662085:	mov    rcx,rdx
  662088:	mov    rdx,r12
  66208b:	mov    rsi,rbx
  66208e:	mov    rdi,rax
  662091:	call   0x662864
  662096:	add    rsp,0x10
  66209a:	pop    rbx
  66209b:	pop    r12
  66209d:	leave
  66209e:	ret
  66209f:	nop
  6620a0:	push   rbp
  6620a1:	mov    rbp,rsp
  6620a4:	mov    QWORD PTR [rbp-0x8],rdi
  6620a8:	leave
  6620a9:	ret
  6620aa:	push   rbp
  6620ab:	mov    rbp,rsp
  6620ae:	sub    rsp,0x20
  6620b2:	mov    QWORD PTR [rbp-0x18],rdi
  6620b6:	mov    rax,QWORD PTR [rbp-0x18]
  6620ba:	add    rax,0x8
  6620be:	mov    rdx,rax
  6620c1:	lea    rax,[rbp-0x10]
  6620c5:	mov    rsi,rdx
  6620c8:	mov    rdi,rax
  6620cb:	call   0x6628f6
  6620d0:	mov    rax,QWORD PTR [rbp-0x10]
  6620d4:	leave
  6620d5:	ret
  6620d6:	push   rbp
  6620d7:	mov    rbp,rsp
  6620da:	mov    QWORD PTR [rbp-0x8],rdi
  6620de:	mov    QWORD PTR [rbp-0x10],rsi
  6620e2:	mov    rax,QWORD PTR [rbp-0x10]
  6620e6:	mov    rdx,QWORD PTR [rax]
  6620e9:	mov    rax,QWORD PTR [rbp-0x8]
  6620ed:	mov    QWORD PTR [rax],rdx
  6620f0:	leave
  6620f1:	ret
  6620f2:	push   rbp
  6620f3:	mov    rbp,rsp
  6620f6:	push   r12
  6620f8:	push   rbx
  6620f9:	sub    rsp,0xb0
  662100:	mov    QWORD PTR [rbp-0x98],rdi
  662107:	mov    QWORD PTR [rbp-0xa0],rsi
  66210e:	mov    QWORD PTR [rbp-0xa8],rdx
  662115:	mov    rbx,QWORD PTR [rbp-0xa0]
  66211c:	mov    rax,QWORD PTR [rbp-0x98]
  662123:	mov    rdi,rax
  662126:	call   0x662852
  66212b:	cmp    rbx,rax
  66212e:	sete   al
  662131:	test   al,al
  662133:	je     0x662227
  662139:	mov    rax,QWORD PTR [rbp-0x98]
  662140:	mov    rdi,rax
  662143:	call   0x662960
  662148:	test   rax,rax
  66214b:	je     0x6621a3
  66214d:	mov    rdx,QWORD PTR [rbp-0xa8]
  662154:	lea    rax,[rbp-0x71]
  662158:	mov    rsi,rdx
  66215b:	mov    rdi,rax
  66215e:	call   0x66294e
  662163:	mov    rbx,rax
  662166:	mov    rax,QWORD PTR [rbp-0x98]
  66216d:	mov    rdi,rax
  662170:	call   0x662910
  662175:	mov    rax,QWORD PTR [rax]
  662178:	mov    rdi,rax
  66217b:	call   0x662922
  662180:	mov    rcx,rax
  662183:	mov    rax,QWORD PTR [rbp-0x98]
  66218a:	mov    rdx,rbx
  66218d:	mov    rsi,rcx
  662190:	mov    rdi,rax
  662193:	call   0x4fab06
  662198:	test   al,al
  66219a:	je     0x6621a3
  66219c:	mov    eax,0x1
  6621a1:	jmp    0x6621a8
  6621a3:	mov    eax,0x0
  6621a8:	test   al,al
  6621aa:	je     0x6621de
  6621ac:	mov    rax,QWORD PTR [rbp-0x98]
  6621b3:	mov    rdi,rax
  6621b6:	call   0x662910
  6621bb:	mov    rdx,QWORD PTR [rax]
  6621be:	mov    rcx,QWORD PTR [rbp-0xa8]
  6621c5:	mov    rax,QWORD PTR [rbp-0x98]
  6621cc:	mov    esi,0x0
  6621d1:	mov    rdi,rax
  6621d4:	call   0x662972
  6621d9:	jmp    0x6625a6
  6621de:	mov    rdx,QWORD PTR [rbp-0xa8]
  6621e5:	mov    rax,QWORD PTR [rbp-0x98]
  6621ec:	mov    rsi,rdx
  6621ef:	mov    rdi,rax
  6621f2:	call   0x662a56
  6621f7:	mov    rcx,rax
  6621fa:	mov    eax,edx
  6621fc:	mov    QWORD PTR [rbp-0xc0],rcx
  662203:	mov    DWORD PTR [rbp-0xb8],eax
  662209:	mov    rax,QWORD PTR [rbp-0xc0]
  662210:	mov    QWORD PTR [rbp-0x70],rax
  662214:	movzx  eax,BYTE PTR [rbp-0xb8]
  66221b:	mov    BYTE PTR [rbp-0x68],al
  66221e:	mov    rax,QWORD PTR [rbp-0x70]
  662222:	jmp    0x6625a6
  662227:	mov    rax,QWORD PTR [rbp-0xa0]
  66222e:	mov    rdi,rax
  662231:	call   0x662922
  662236:	mov    rbx,rax
  662239:	mov    rdx,QWORD PTR [rbp-0xa8]
  662240:	lea    rax,[rbp-0x52]
  662244:	mov    rsi,rdx
  662247:	mov    rdi,rax
  66224a:	call   0x66294e
  66224f:	mov    rcx,rax
  662252:	mov    rax,QWORD PTR [rbp-0x98]
  662259:	mov    rdx,rbx
  66225c:	mov    rsi,rcx
  66225f:	mov    rdi,rax
  662262:	call   0x4fab06
  662267:	test   al,al
  662269:	je     0x6623e0
  66226f:	mov    rax,QWORD PTR [rbp-0xa0]
  662276:	mov    QWORD PTR [rbp-0x80],rax
  66227a:	mov    rbx,QWORD PTR [rbp-0xa0]
  662281:	mov    rax,QWORD PTR [rbp-0x98]
  662288:	mov    rdi,rax
  66228b:	call   0x662cc8
  662290:	mov    rax,QWORD PTR [rax]
  662293:	cmp    rbx,rax
  662296:	sete   al
  662299:	test   al,al
  66229b:	je     0x6622e5
  66229d:	mov    rax,QWORD PTR [rbp-0x98]
  6622a4:	mov    rdi,rax
  6622a7:	call   0x662cc8
  6622ac:	mov    r12,QWORD PTR [rax]
  6622af:	mov    rax,QWORD PTR [rbp-0x98]
  6622b6:	mov    rdi,rax
  6622b9:	call   0x662cc8
  6622be:	mov    rbx,QWORD PTR [rax]
  6622c1:	mov    rdx,QWORD PTR [rbp-0xa8]
  6622c8:	mov    rax,QWORD PTR [rbp-0x98]
  6622cf:	mov    rcx,rdx
  6622d2:	mov    rdx,r12
  6622d5:	mov    rsi,rbx
  6622d8:	mov    rdi,rax
  6622db:	call   0x662972
  6622e0:	jmp    0x6625a6
  6622e5:	mov    rdx,QWORD PTR [rbp-0xa8]
  6622ec:	lea    rax,[rbp-0x51]
  6622f0:	mov    rsi,rdx
  6622f3:	mov    rdi,rax
  6622f6:	call   0x66294e
  6622fb:	mov    rbx,rax
  6622fe:	lea    rax,[rbp-0x80]
  662302:	mov    rdi,rax
  662305:	call   0x662cda
  66230a:	mov    rax,QWORD PTR [rax]
  66230d:	mov    rdi,rax
  662310:	call   0x662922
  662315:	mov    rcx,rax
  662318:	mov    rax,QWORD PTR [rbp-0x98]
  66231f:	mov    rdx,rbx
  662322:	mov    rsi,rcx
  662325:	mov    rdi,rax
  662328:	call   0x4fab06
  66232d:	test   al,al
  66232f:	je     0x662397
  662331:	mov    rax,QWORD PTR [rbp-0x80]
  662335:	mov    rdi,rax
  662338:	call   0x662d02
  66233d:	test   rax,rax
  662340:	sete   al
  662343:	test   al,al
  662345:	je     0x66236b
  662347:	mov    rdx,QWORD PTR [rbp-0x80]
  66234b:	mov    rcx,QWORD PTR [rbp-0xa8]
  662352:	mov    rax,QWORD PTR [rbp-0x98]
  662359:	mov    esi,0x0
  66235e:	mov    rdi,rax
  662361:	call   0x662972
  662366:	jmp    0x6625a6
  66236b:	mov    rdx,QWORD PTR [rbp-0xa0]
  662372:	mov    rbx,QWORD PTR [rbp-0xa0]
  662379:	mov    rcx,QWORD PTR [rbp-0xa8]
  662380:	mov    rax,QWORD PTR [rbp-0x98]
  662387:	mov    rsi,rbx
  66238a:	mov    rdi,rax
  66238d:	call   0x662972
  662392:	jmp    0x6625a6
  662397:	mov    rdx,QWORD PTR [rbp-0xa8]
  66239e:	mov    rax,QWORD PTR [rbp-0x98]
  6623a5:	mov    rsi,rdx
  6623a8:	mov    rdi,rax
  6623ab:	call   0x662a56
  6623b0:	mov    rcx,rax
  6623b3:	mov    eax,edx
  6623b5:	mov    QWORD PTR [rbp-0xc0],rcx
  6623bc:	mov    DWORD PTR [rbp-0xb8],eax
  6623c2:	mov    rax,QWORD PTR [rbp-0xc0]
  6623c9:	mov    QWORD PTR [rbp-0x50],rax
  6623cd:	movzx  eax,BYTE PTR [rbp-0xb8]
  6623d4:	mov    BYTE PTR [rbp-0x48],al
  6623d7:	mov    rax,QWORD PTR [rbp-0x50]
  6623db:	jmp    0x6625a6
  6623e0:	mov    rdx,QWORD PTR [rbp-0xa8]
  6623e7:	lea    rax,[rbp-0x32]
  6623eb:	mov    rsi,rdx
  6623ee:	mov    rdi,rax
  6623f1:	call   0x66294e
  6623f6:	mov    rbx,rax
  6623f9:	mov    rax,QWORD PTR [rbp-0xa0]
  662400:	mov    rdi,rax
  662403:	call   0x662922
  662408:	mov    rcx,rax
  66240b:	mov    rax,QWORD PTR [rbp-0x98]
  662412:	mov    rdx,rbx
  662415:	mov    rsi,rcx
  662418:	mov    rdi,rax
  66241b:	call   0x4fab06
  662420:	test   al,al
  662422:	je     0x662589
  662428:	mov    rax,QWORD PTR [rbp-0xa0]
  66242f:	mov    QWORD PTR [rbp-0x90],rax
  662436:	mov    rbx,QWORD PTR [rbp-0xa0]
  66243d:	mov    rax,QWORD PTR [rbp-0x98]
  662444:	mov    rdi,rax
  662447:	call   0x662910
  66244c:	mov    rax,QWORD PTR [rax]
  66244f:	cmp    rbx,rax
  662452:	sete   al
  662455:	test   al,al
  662457:	je     0x66248b
  662459:	mov    rax,QWORD PTR [rbp-0x98]
  662460:	mov    rdi,rax
  662463:	call   0x662910
  662468:	mov    rdx,QWORD PTR [rax]
  66246b:	mov    rcx,QWORD PTR [rbp-0xa8]
  662472:	mov    rax,QWORD PTR [rbp-0x98]
  662479:	mov    esi,0x0
  66247e:	mov    rdi,rax
  662481:	call   0x662972
  662486:	jmp    0x6625a6
  66248b:	lea    rax,[rbp-0x90]
  662492:	mov    rdi,rax
  662495:	call   0x662d14
  66249a:	mov    rax,QWORD PTR [rax]
  66249d:	mov    rdi,rax
  6624a0:	call   0x662922
  6624a5:	mov    rbx,rax
  6624a8:	mov    rdx,QWORD PTR [rbp-0xa8]
  6624af:	lea    rax,[rbp-0x31]
  6624b3:	mov    rsi,rdx
  6624b6:	mov    rdi,rax
  6624b9:	call   0x66294e
  6624be:	mov    rcx,rax
  6624c1:	mov    rax,QWORD PTR [rbp-0x98]
  6624c8:	mov    rdx,rbx
  6624cb:	mov    rsi,rcx
  6624ce:	mov    rdi,rax
  6624d1:	call   0x4fab06
  6624d6:	test   al,al
  6624d8:	je     0x662543
  6624da:	mov    rax,QWORD PTR [rbp-0xa0]
  6624e1:	mov    rdi,rax
  6624e4:	call   0x662d02
  6624e9:	test   rax,rax
  6624ec:	sete   al
  6624ef:	test   al,al
  6624f1:	je     0x66251a
  6624f3:	mov    rdx,QWORD PTR [rbp-0xa0]
  6624fa:	mov    rcx,QWORD PTR [rbp-0xa8]
  662501:	mov    rax,QWORD PTR [rbp-0x98]
  662508:	mov    esi,0x0
  66250d:	mov    rdi,rax
  662510:	call   0x662972
  662515:	jmp    0x6625a6
  66251a:	mov    rdx,QWORD PTR [rbp-0x90]
  662521:	mov    rbx,QWORD PTR [rbp-0x90]
  662528:	mov    rcx,QWORD PTR [rbp-0xa8]
  66252f:	mov    rax,QWORD PTR [rbp-0x98]
  662536:	mov    rsi,rbx
  662539:	mov    rdi,rax
  66253c:	call   0x662972
  662541:	jmp    0x6625a6
  662543:	mov    rdx,QWORD PTR [rbp-0xa8]
  66254a:	mov    rax,QWORD PTR [rbp-0x98]
  662551:	mov    rsi,rdx
  662554:	mov    rdi,rax
  662557:	call   0x662a56
  66255c:	mov    rcx,rax
  66255f:	mov    eax,edx
  662561:	mov    QWORD PTR [rbp-0xc0],rcx
  662568:	mov    DWORD PTR [rbp-0xb8],eax
  66256e:	mov    rax,QWORD PTR [rbp-0xc0]
  662575:	mov    QWORD PTR [rbp-0x30],rax
  662579:	movzx  eax,BYTE PTR [rbp-0xb8]
  662580:	mov    BYTE PTR [rbp-0x28],al
  662583:	mov    rax,QWORD PTR [rbp-0x30]
  662587:	jmp    0x6625a6
  662589:	mov    rax,QWORD PTR [rbp-0xa0]
  662590:	mov    rdx,rax
  662593:	lea    rax,[rbp-0x20]
  662597:	mov    rsi,rdx
  66259a:	mov    rdi,rax
  66259d:	call   0x6628f6
  6625a2:	mov    rax,QWORD PTR [rbp-0x20]
  6625a6:	add    rsp,0xb0
  6625ad:	pop    rbx
  6625ae:	pop    r12
  6625b0:	leave
  6625b1:	ret
  6625b2:	push   rbp
  6625b3:	mov    rbp,rsp
  6625b6:	mov    QWORD PTR [rbp-0x8],rdi
  6625ba:	mov    QWORD PTR [rbp-0x10],rsi
  6625be:	mov    rax,QWORD PTR [rbp-0x8]
  6625c2:	mov    rdx,QWORD PTR [rbp-0x10]
  6625c6:	mov    QWORD PTR [rax],rdx
  6625c9:	leave
  6625ca:	ret
  6625cb:	push   rbp
  6625cc:	mov    rbp,rsp
  6625cf:	mov    QWORD PTR [rbp-0x8],rdi
  6625d3:	leave
  6625d4:	ret
  6625d5:	push   rbp
  6625d6:	mov    rbp,rsp
  6625d9:	sub    rsp,0x30
  6625dd:	mov    QWORD PTR [rbp-0x20],rdi
  6625e1:	mov    QWORD PTR [rbp-0x30],rsi
  6625e5:	mov    QWORD PTR [rbp-0x8],0x0
  6625ed:	jmp    0x662600
  6625ef:	lea    rax,[rbp-0x20]
  6625f3:	mov    rdi,rax
  6625f6:	call   0x662d5e
  6625fb:	add    QWORD PTR [rbp-0x8],0x1
  662600:	lea    rdx,[rbp-0x30]
  662604:	lea    rax,[rbp-0x20]
  662608:	mov    rsi,rdx
  66260b:	mov    rdi,rax
  66260e:	call   0x662d3c
  662613:	test   al,al
  662615:	jne    0x6625ef
  662617:	mov    rax,QWORD PTR [rbp-0x8]
  66261b:	leave
  66261c:	ret
  66261d:	nop
  66261e:	push   rbp
  66261f:	mov    rbp,rsp
  662622:	push   r12
  662624:	push   rbx
  662625:	sub    rsp,0x20
  662629:	mov    QWORD PTR [rbp-0x28],rdi
  66262d:	mov    QWORD PTR [rbp-0x30],rsi
  662631:	mov    rax,QWORD PTR [rbp-0x28]
  662635:	mov    rdi,rax
  662638:	call   0x662d7e
  66263d:	mov    QWORD PTR [rbp-0x18],rax
  662641:	mov    rax,QWORD PTR [rbp-0x18]
  662645:	lea    rbx,[rax+0x10]
  662649:	mov    rdx,QWORD PTR [rbp-0x28]
  66264d:	lea    rax,[rbp-0x19]
  662651:	mov    rsi,rdx
  662654:	mov    rdi,rax
  662657:	call   0x661e7e
  66265c:	lea    rax,[rbp-0x19]
  662660:	mov    rdx,QWORD PTR [rbp-0x30]
  662664:	mov    rsi,rbx
  662667:	mov    rdi,rax
  66266a:	call   0x662da2
  66266f:	jmp    0x66268a
  662671:	mov    ebx,edx
  662673:	mov    r12,rax
  662676:	lea    rax,[rbp-0x19]
  66267a:	mov    rdi,rax
  66267d:	call   0x661eba
  662682:	mov    rax,r12
  662685:	movsxd rdx,ebx
  662688:	jmp    0x6626a3
  66268a:	lea    rax,[rbp-0x19]
  66268e:	mov    rdi,rax
  662691:	call   0x661eba
  662696:	mov    rax,QWORD PTR [rbp-0x18]
  66269a:	add    rsp,0x20
  66269e:	pop    rbx
  66269f:	pop    r12
  6626a1:	leave
  6626a2:	ret
  6626a3:	mov    rdi,rax
  6626a6:	call   0x44ae58
  6626ab:	mov    rax,QWORD PTR [rbp-0x28]
  6626af:	mov    rdx,QWORD PTR [rbp-0x18]
  6626b3:	mov    rsi,rdx
  6626b6:	mov    rdi,rax
  6626b9:	call   0x661ee2
  6626be:	call   0x44bb88
  6626c3:	mov    ebx,edx
  6626c5:	mov    r12,rax
  6626c8:	call   0x44bab8
  6626cd:	mov    rax,r12
  6626d0:	movsxd rdx,ebx
  6626d3:	mov    rdi,rax
  6626d6:	call   0x44b828
  6626db:	nop
  6626dc:	push   rbp
  6626dd:	mov    rbp,rsp
  6626e0:	sub    rsp,0x10
  6626e4:	mov    QWORD PTR [rbp-0x8],rdi
  6626e8:	mov    rax,QWORD PTR [rbp-0x8]
  6626ec:	mov    rdi,rax
  6626ef:	call   0x662ddc
  6626f4:	leave
  6626f5:	ret
  6626f6:	push   rbp
  6626f7:	mov    rbp,rsp
  6626fa:	mov    QWORD PTR [rbp-0x8],rdi
  6626fe:	mov    rax,QWORD PTR [rbp-0x8]
  662702:	leave
  662703:	ret
  662704:	push   rbp
  662705:	mov    rbp,rsp
  662708:	sub    rsp,0x10
  66270c:	mov    QWORD PTR [rbp-0x8],rdi
  662710:	mov    QWORD PTR [rbp-0x10],rsi
  662714:	mov    rax,QWORD PTR [rbp-0x8]
  662718:	mov    rdi,rax
  66271b:	call   0x662de6
  662720:	leave
  662721:	ret
  662722:	push   rbp
  662723:	mov    rbp,rsp
  662726:	mov    QWORD PTR [rbp-0x8],rdi
  66272a:	leave
  66272b:	ret
  66272c:	push   rbp
  66272d:	mov    rbp,rsp
  662730:	sub    rsp,0x20
  662734:	mov    QWORD PTR [rbp-0x8],rdi
  662738:	mov    QWORD PTR [rbp-0x10],rsi
  66273c:	mov    QWORD PTR [rbp-0x18],rdx
  662740:	mov    rax,QWORD PTR [rbp-0x10]
  662744:	mov    rdi,rax
  662747:	call   0x13543c0
  66274c:	leave
  66274d:	ret
  66274e:	push   rbp
  66274f:	mov    rbp,rsp
  662752:	sub    rsp,0x10
  662756:	mov    QWORD PTR [rbp-0x8],rdi
  66275a:	mov    rax,QWORD PTR [rbp-0x8]
  66275e:	mov    rdi,rax
  662761:	call   0x662df0
  662766:	leave
  662767:	ret
  662768:	push   rbp
  662769:	mov    rbp,rsp
  66276c:	mov    QWORD PTR [rbp-0x8],rdi
  662770:	mov    rax,QWORD PTR [rbp-0x8]
  662774:	mov    DWORD PTR [rax+0x8],0x0
  66277b:	mov    rax,QWORD PTR [rbp-0x8]
  66277f:	mov    QWORD PTR [rax+0x10],0x0
  662787:	mov    rax,QWORD PTR [rbp-0x8]
  66278b:	lea    rdx,[rax+0x8]
  66278f:	mov    rax,QWORD PTR [rbp-0x8]
  662793:	mov    QWORD PTR [rax+0x18],rdx
  662797:	mov    rax,QWORD PTR [rbp-0x8]
  66279b:	lea    rdx,[rax+0x8]
  66279f:	mov    rax,QWORD PTR [rbp-0x8]
  6627a3:	mov    QWORD PTR [rax+0x20],rdx
  6627a7:	leave
  6627a8:	ret
  6627a9:	nop
  6627aa:	push   rbp
  6627ab:	mov    rbp,rsp
  6627ae:	push   r12
  6627b0:	push   rbx
  6627b1:	sub    rsp,0x10
  6627b5:	mov    rbx,rdi
  6627b8:	mov    QWORD PTR [rbp-0x18],rsi
  6627bc:	mov    r12,rbx
  6627bf:	mov    rax,QWORD PTR [rbp-0x18]
  6627c3:	mov    rdi,rax
  6627c6:	call   0x662dfa
  6627cb:	mov    rsi,rax
  6627ce:	mov    rdi,r12
  6627d1:	call   0x662e08
  6627d6:	mov    rax,rbx
  6627d9:	mov    rax,rbx
  6627dc:	add    rsp,0x10
  6627e0:	pop    rbx
  6627e1:	pop    r12
  6627e3:	leave
  6627e4:	ret
  6627e5:	nop
  6627e6:	push   rbp
  6627e7:	mov    rbp,rsp
  6627ea:	sub    rsp,0x10
  6627ee:	mov    QWORD PTR [rbp-0x8],rdi
  6627f2:	mov    rax,QWORD PTR [rbp-0x8]
  6627f6:	mov    rdi,rax
  6627f9:	call   0x662e26
  6627fe:	leave
  6627ff:	ret
  662800:	push   rbp
  662801:	mov    rbp,rsp
  662804:	mov    QWORD PTR [rbp-0x8],rdi
  662808:	leave
  662809:	ret
  66280a:	push   rbp
  66280b:	mov    rbp,rsp
  66280e:	sub    rsp,0x10
  662812:	mov    QWORD PTR [rbp-0x8],rdi
  662816:	mov    QWORD PTR [rbp-0x10],rsi
  66281a:	mov    rax,QWORD PTR [rbp-0x10]
  66281e:	mov    rdi,rax
  662821:	call   0x662800
  662826:	leave
  662827:	ret
  662828:	push   rbp
  662829:	mov    rbp,rsp
  66282c:	sub    rsp,0x10
  662830:	mov    QWORD PTR [rbp-0x8],rdi
  662834:	mov    QWORD PTR [rbp-0x10],rsi
  662838:	mov    rax,QWORD PTR [rbp-0x8]
  66283c:	mov    rcx,QWORD PTR [rbp-0x10]
  662840:	mov    edx,0x1
  662845:	mov    rsi,rcx
  662848:	mov    rdi,rax
  66284b:	call   0x662e30
  662850:	leave
  662851:	ret
  662852:	push   rbp
  662853:	mov    rbp,rsp
  662856:	mov    QWORD PTR [rbp-0x8],rdi
  66285a:	mov    rax,QWORD PTR [rbp-0x8]
  66285e:	add    rax,0x8
  662862:	leave
  662863:	ret
  662864:	push   rbp
  662865:	mov    rbp,rsp
  662868:	sub    rsp,0x30
  66286c:	mov    QWORD PTR [rbp-0x18],rdi
  662870:	mov    QWORD PTR [rbp-0x20],rsi
  662874:	mov    QWORD PTR [rbp-0x28],rdx
  662878:	mov    QWORD PTR [rbp-0x30],rcx
  66287c:	jmp    0x6628d1
  66287e:	mov    rax,QWORD PTR [rbp-0x20]
  662882:	mov    rdi,rax
  662885:	call   0x662e52
  66288a:	mov    rcx,rax
  66288d:	mov    rax,QWORD PTR [rbp-0x18]
  662891:	mov    rdx,QWORD PTR [rbp-0x30]
  662895:	mov    rsi,rcx
  662898:	mov    rdi,rax
  66289b:	call   0x4fab06
  6628a0:	xor    eax,0x1
  6628a3:	test   al,al
  6628a5:	je     0x6628c1
  6628a7:	mov    rax,QWORD PTR [rbp-0x20]
  6628ab:	mov    QWORD PTR [rbp-0x28],rax
  6628af:	mov    rax,QWORD PTR [rbp-0x20]
  6628b3:	mov    rdi,rax
  6628b6:	call   0x661fb4
  6628bb:	mov    QWORD PTR [rbp-0x20],rax
  6628bf:	jmp    0x6628d1
  6628c1:	mov    rax,QWORD PTR [rbp-0x20]
  6628c5:	mov    rdi,rax
  6628c8:	call   0x661fa2
  6628cd:	mov    QWORD PTR [rbp-0x20],rax
  6628d1:	cmp    QWORD PTR [rbp-0x20],0x0
  6628d6:	setne  al
  6628d9:	test   al,al
  6628db:	jne    0x66287e
  6628dd:	mov    rdx,QWORD PTR [rbp-0x28]
  6628e1:	lea    rax,[rbp-0x10]
  6628e5:	mov    rsi,rdx
  6628e8:	mov    rdi,rax
  6628eb:	call   0x6628f6
  6628f0:	mov    rax,QWORD PTR [rbp-0x10]
  6628f4:	leave
  6628f5:	ret
  6628f6:	push   rbp
  6628f7:	mov    rbp,rsp
  6628fa:	mov    QWORD PTR [rbp-0x8],rdi
  6628fe:	mov    QWORD PTR [rbp-0x10],rsi
  662902:	mov    rdx,QWORD PTR [rbp-0x10]
  662906:	mov    rax,QWORD PTR [rbp-0x8]
  66290a:	mov    QWORD PTR [rax],rdx
  66290d:	leave
  66290e:	ret
  66290f:	nop
  662910:	push   rbp
  662911:	mov    rbp,rsp
  662914:	mov    QWORD PTR [rbp-0x8],rdi
  662918:	mov    rax,QWORD PTR [rbp-0x8]
  66291c:	add    rax,0x20
  662920:	leave
  662921:	ret
  662922:	push   rbp
  662923:	mov    rbp,rsp
  662926:	sub    rsp,0x20
  66292a:	mov    QWORD PTR [rbp-0x18],rdi
  66292e:	mov    rax,QWORD PTR [rbp-0x18]
  662932:	mov    rdi,rax
  662935:	call   0x662e7e
  66293a:	mov    rdx,rax
  66293d:	lea    rax,[rbp-0x1]
  662941:	mov    rsi,rdx
  662944:	mov    rdi,rax
  662947:	call   0x66294e
  66294c:	leave
  66294d:	ret
  66294e:	push   rbp
  66294f:	mov    rbp,rsp
  662952:	mov    QWORD PTR [rbp-0x8],rdi
  662956:	mov    QWORD PTR [rbp-0x10],rsi
  66295a:	mov    rax,QWORD PTR [rbp-0x10]
  66295e:	leave
  66295f:	ret
  662960:	push   rbp
  662961:	mov    rbp,rsp
  662964:	mov    QWORD PTR [rbp-0x8],rdi
  662968:	mov    rax,QWORD PTR [rbp-0x8]
  66296c:	mov    rax,QWORD PTR [rax+0x28]
  662970:	leave
  662971:	ret
  662972:	push   rbp
  662973:	mov    rbp,rsp
  662976:	push   rbx
  662977:	sub    rsp,0x58
  66297b:	mov    QWORD PTR [rbp-0x48],rdi
  66297f:	mov    QWORD PTR [rbp-0x50],rsi
  662983:	mov    QWORD PTR [rbp-0x58],rdx
  662987:	mov    QWORD PTR [rbp-0x60],rcx
  66298b:	cmp    QWORD PTR [rbp-0x50],0x0
  662990:	jne    0x6629df
  662992:	mov    rax,QWORD PTR [rbp-0x48]
  662996:	mov    rdi,rax
  662999:	call   0x662852
  66299e:	cmp    rax,QWORD PTR [rbp-0x58]
  6629a2:	je     0x6629df
  6629a4:	mov    rax,QWORD PTR [rbp-0x58]
  6629a8:	mov    rdi,rax
  6629ab:	call   0x662922
  6629b0:	mov    rbx,rax
  6629b3:	mov    rdx,QWORD PTR [rbp-0x60]
  6629b7:	lea    rax,[rbp-0x31]
  6629bb:	mov    rsi,rdx
  6629be:	mov    rdi,rax
  6629c1:	call   0x66294e
  6629c6:	mov    rcx,rax
  6629c9:	mov    rax,QWORD PTR [rbp-0x48]
  6629cd:	mov    rdx,rbx
  6629d0:	mov    rsi,rcx
  6629d3:	mov    rdi,rax
  6629d6:	call   0x4fab06
  6629db:	test   al,al
  6629dd:	je     0x6629e6
  6629df:	mov    eax,0x1
  6629e4:	jmp    0x6629eb
  6629e6:	mov    eax,0x0
  6629eb:	mov    BYTE PTR [rbp-0x19],al
  6629ee:	mov    rdx,QWORD PTR [rbp-0x60]
  6629f2:	mov    rax,QWORD PTR [rbp-0x48]
  6629f6:	mov    rsi,rdx
  6629f9:	mov    rdi,rax
  6629fc:	call   0x662e90
  662a01:	mov    QWORD PTR [rbp-0x18],rax
  662a05:	mov    rax,QWORD PTR [rbp-0x48]
  662a09:	lea    rcx,[rax+0x8]
  662a0d:	mov    rbx,QWORD PTR [rbp-0x18]
  662a11:	movzx  eax,BYTE PTR [rbp-0x19]
  662a15:	mov    rdx,QWORD PTR [rbp-0x58]
  662a19:	mov    rsi,rbx
  662a1c:	mov    edi,eax
  662a1e:	call   0x44c058
  662a23:	mov    rax,QWORD PTR [rbp-0x48]
  662a27:	mov    rax,QWORD PTR [rax+0x28]
  662a2b:	lea    rdx,[rax+0x1]
  662a2f:	mov    rax,QWORD PTR [rbp-0x48]
  662a33:	mov    QWORD PTR [rax+0x28],rdx
  662a37:	mov    rdx,QWORD PTR [rbp-0x18]
  662a3b:	lea    rax,[rbp-0x30]
  662a3f:	mov    rsi,rdx
  662a42:	mov    rdi,rax
  662a45:	call   0x6628f6
  662a4a:	mov    rax,QWORD PTR [rbp-0x30]
  662a4e:	add    rsp,0x58
  662a52:	pop    rbx
  662a53:	leave
  662a54:	ret
  662a55:	nop
  662a56:	push   rbp
  662a57:	mov    rbp,rsp
  662a5a:	push   rbx
  662a5b:	sub    rsp,0xe8
  662a62:	mov    QWORD PTR [rbp-0xd8],rdi
  662a69:	mov    QWORD PTR [rbp-0xe0],rsi
  662a70:	mov    rax,QWORD PTR [rbp-0xd8]
  662a77:	mov    rdi,rax
  662a7a:	call   0x661b8e
  662a7f:	mov    QWORD PTR [rbp-0x28],rax
  662a83:	mov    rax,QWORD PTR [rbp-0xd8]
  662a8a:	mov    rdi,rax
  662a8d:	call   0x662852
  662a92:	mov    QWORD PTR [rbp-0x20],rax
  662a96:	mov    BYTE PTR [rbp-0x11],0x1
  662a9a:	jmp    0x662b0b
  662a9c:	mov    rax,QWORD PTR [rbp-0x28]
  662aa0:	mov    QWORD PTR [rbp-0x20],rax
  662aa4:	mov    rax,QWORD PTR [rbp-0x28]
  662aa8:	mov    rdi,rax
  662aab:	call   0x662e52
  662ab0:	mov    rbx,rax
  662ab3:	mov    rdx,QWORD PTR [rbp-0xe0]
  662aba:	lea    rax,[rbp-0xc1]
  662ac1:	mov    rsi,rdx
  662ac4:	mov    rdi,rax
  662ac7:	call   0x66294e
  662acc:	mov    rcx,rax
  662acf:	mov    rax,QWORD PTR [rbp-0xd8]
  662ad6:	mov    rdx,rbx
  662ad9:	mov    rsi,rcx
  662adc:	mov    rdi,rax
  662adf:	call   0x4fab06
  662ae4:	mov    BYTE PTR [rbp-0x11],al
  662ae7:	cmp    BYTE PTR [rbp-0x11],0x0
  662aeb:	je     0x662afb
  662aed:	mov    rax,QWORD PTR [rbp-0x28]
  662af1:	mov    rdi,rax
  662af4:	call   0x661fb4
  662af9:	jmp    0x662b07
  662afb:	mov    rax,QWORD PTR [rbp-0x28]
  662aff:	mov    rdi,rax
  662b02:	call   0x661fa2
  662b07:	mov    QWORD PTR [rbp-0x28],rax
  662b0b:	cmp    QWORD PTR [rbp-0x28],0x0
  662b10:	setne  al
  662b13:	test   al,al
  662b15:	jne    0x662a9c
  662b17:	mov    rdx,QWORD PTR [rbp-0x20]
  662b1b:	lea    rax,[rbp-0xd0]
  662b22:	mov    rsi,rdx
  662b25:	mov    rdi,rax
  662b28:	call   0x6628f6
  662b2d:	cmp    BYTE PTR [rbp-0x11],0x0
  662b31:	je     0x662be2
  662b37:	mov    rax,QWORD PTR [rbp-0xd8]
  662b3e:	mov    rdi,rax
  662b41:	call   0x662f4e
  662b46:	mov    QWORD PTR [rbp-0xc0],rax
  662b4d:	lea    rdx,[rbp-0xc0]
  662b54:	lea    rax,[rbp-0xd0]
  662b5b:	mov    rsi,rdx
  662b5e:	mov    rdi,rax
  662b61:	call   0x661c10
  662b66:	test   al,al
  662b68:	je     0x662bd3
  662b6a:	mov    BYTE PTR [rbp-0x81],0x1
  662b71:	mov    rdx,QWORD PTR [rbp-0x20]
  662b75:	mov    rbx,QWORD PTR [rbp-0x28]
  662b79:	mov    rcx,QWORD PTR [rbp-0xe0]
  662b80:	mov    rax,QWORD PTR [rbp-0xd8]
  662b87:	mov    rsi,rbx
  662b8a:	mov    rdi,rax
  662b8d:	call   0x662972
  662b92:	mov    QWORD PTR [rbp-0x80],rax
  662b96:	lea    rdx,[rbp-0x81]
  662b9d:	lea    rcx,[rbp-0x80]
  662ba1:	lea    rax,[rbp-0xa0]
  662ba8:	mov    rsi,rcx
  662bab:	mov    rdi,rax
  662bae:	call   0x662f7a
  662bb3:	mov    rax,QWORD PTR [rbp-0xa0]
  662bba:	mov    QWORD PTR [rbp-0xb0],rax
  662bc1:	movzx  eax,BYTE PTR [rbp-0x98]
  662bc8:	mov    BYTE PTR [rbp-0xa8],al
  662bce:	jmp    0x662cb0
  662bd3:	lea    rax,[rbp-0xd0]
  662bda:	mov    rdi,rax
  662bdd:	call   0x662fa8
  662be2:	mov    rdx,QWORD PTR [rbp-0xe0]
  662be9:	lea    rax,[rbp-0x71]
  662bed:	mov    rsi,rdx
  662bf0:	mov    rdi,rax
  662bf3:	call   0x66294e
  662bf8:	mov    rbx,rax
  662bfb:	mov    rax,QWORD PTR [rbp-0xd0]
  662c02:	mov    rdi,rax
  662c05:	call   0x662922
  662c0a:	mov    rcx,rax
  662c0d:	mov    rax,QWORD PTR [rbp-0xd8]
  662c14:	mov    rdx,rbx
  662c17:	mov    rsi,rcx
  662c1a:	mov    rdi,rax
  662c1d:	call   0x4fab06
  662c22:	test   al,al
  662c24:	je     0x662c7d
  662c26:	mov    BYTE PTR [rbp-0x51],0x1
  662c2a:	mov    rdx,QWORD PTR [rbp-0x20]
  662c2e:	mov    rbx,QWORD PTR [rbp-0x28]
  662c32:	mov    rcx,QWORD PTR [rbp-0xe0]
  662c39:	mov    rax,QWORD PTR [rbp-0xd8]
  662c40:	mov    rsi,rbx
  662c43:	mov    rdi,rax
  662c46:	call   0x662972
  662c4b:	mov    QWORD PTR [rbp-0x50],rax
  662c4f:	lea    rdx,[rbp-0x51]
  662c53:	lea    rcx,[rbp-0x50]
  662c57:	lea    rax,[rbp-0x70]
  662c5b:	mov    rsi,rcx
  662c5e:	mov    rdi,rax
  662c61:	call   0x662f7a
  662c66:	mov    rax,QWORD PTR [rbp-0x70]
  662c6a:	mov    QWORD PTR [rbp-0xb0],rax
  662c71:	movzx  eax,BYTE PTR [rbp-0x68]
  662c75:	mov    BYTE PTR [rbp-0xa8],al
  662c7b:	jmp    0x662cb0
  662c7d:	mov    BYTE PTR [rbp-0x29],0x0
  662c81:	lea    rdx,[rbp-0x29]
  662c85:	lea    rcx,[rbp-0xd0]
  662c8c:	lea    rax,[rbp-0x40]
  662c90:	mov    rsi,rcx
  662c93:	mov    rdi,rax
  662c96:	call   0x662f7a
  662c9b:	mov    rax,QWORD PTR [rbp-0x40]
  662c9f:	mov    QWORD PTR [rbp-0xb0],rax
  662ca6:	movzx  eax,BYTE PTR [rbp-0x38]
  662caa:	mov    BYTE PTR [rbp-0xa8],al
  662cb0:	mov    rax,QWORD PTR [rbp-0xb0]
  662cb7:	mov    edx,DWORD PTR [rbp-0xa8]
  662cbd:	add    rsp,0xe8
  662cc4:	pop    rbx
  662cc5:	leave
  662cc6:	ret
  662cc7:	nop
  662cc8:	push   rbp
  662cc9:	mov    rbp,rsp
  662ccc:	mov    QWORD PTR [rbp-0x8],rdi
  662cd0:	mov    rax,QWORD PTR [rbp-0x8]
  662cd4:	add    rax,0x18
  662cd8:	leave
  662cd9:	ret
  662cda:	push   rbp
  662cdb:	mov    rbp,rsp
  662cde:	sub    rsp,0x10
  662ce2:	mov    QWORD PTR [rbp-0x8],rdi
  662ce6:	mov    rax,QWORD PTR [rbp-0x8]
  662cea:	mov    rax,QWORD PTR [rax]
  662ced:	mov    rdi,rax
  662cf0:	call   0x44bff8
  662cf5:	mov    rdx,QWORD PTR [rbp-0x8]
  662cf9:	mov    QWORD PTR [rdx],rax
  662cfc:	mov    rax,QWORD PTR [rbp-0x8]
  662d00:	leave
  662d01:	ret
  662d02:	push   rbp
  662d03:	mov    rbp,rsp
  662d06:	mov    QWORD PTR [rbp-0x8],rdi
  662d0a:	mov    rax,QWORD PTR [rbp-0x8]
  662d0e:	mov    rax,QWORD PTR [rax+0x18]
  662d12:	leave
  662d13:	ret
  662d14:	push   rbp
  662d15:	mov    rbp,rsp
  662d18:	sub    rsp,0x10
  662d1c:	mov    QWORD PTR [rbp-0x8],rdi
  662d20:	mov    rax,QWORD PTR [rbp-0x8]
  662d24:	mov    rax,QWORD PTR [rax]
  662d27:	mov    rdi,rax
  662d2a:	call   0x44bd58
  662d2f:	mov    rdx,QWORD PTR [rbp-0x8]
  662d33:	mov    QWORD PTR [rdx],rax
  662d36:	mov    rax,QWORD PTR [rbp-0x8]
  662d3a:	leave
  662d3b:	ret
  662d3c:	push   rbp
  662d3d:	mov    rbp,rsp
  662d40:	mov    QWORD PTR [rbp-0x8],rdi
  662d44:	mov    QWORD PTR [rbp-0x10],rsi
  662d48:	mov    rax,QWORD PTR [rbp-0x8]
  662d4c:	mov    rdx,QWORD PTR [rax]
  662d4f:	mov    rax,QWORD PTR [rbp-0x10]
  662d53:	mov    rax,QWORD PTR [rax]
  662d56:	cmp    rdx,rax
  662d59:	setne  al
  662d5c:	leave
  662d5d:	ret
  662d5e:	push   rbp
  662d5f:	mov    rbp,rsp
  662d62:	mov    QWORD PTR [rbp-0x8],rdi
  662d66:	mov    rax,QWORD PTR [rbp-0x8]
  662d6a:	mov    rax,QWORD PTR [rax]
  662d6d:	mov    rdx,QWORD PTR [rax]
  662d70:	mov    rax,QWORD PTR [rbp-0x8]
  662d74:	mov    QWORD PTR [rax],rdx
  662d77:	mov    rax,QWORD PTR [rbp-0x8]
  662d7b:	leave
  662d7c:	ret
  662d7d:	nop
  662d7e:	push   rbp
  662d7f:	mov    rbp,rsp
  662d82:	sub    rsp,0x10
  662d86:	mov    QWORD PTR [rbp-0x8],rdi
  662d8a:	mov    rax,QWORD PTR [rbp-0x8]
  662d8e:	mov    edx,0x0
  662d93:	mov    esi,0x1
  662d98:	mov    rdi,rax
  662d9b:	call   0x662fd0
  662da0:	leave
  662da1:	ret
  662da2:	push   rbp
  662da3:	mov    rbp,rsp
  662da6:	sub    rsp,0x20
  662daa:	mov    QWORD PTR [rbp-0x8],rdi
  662dae:	mov    QWORD PTR [rbp-0x10],rsi
  662db2:	mov    QWORD PTR [rbp-0x18],rdx
  662db6:	mov    rax,QWORD PTR [rbp-0x10]
  662dba:	mov    rsi,rax
  662dbd:	mov    edi,0x8
  662dc2:	call   0x45d136
  662dc7:	mov    rdx,rax
  662dca:	test   rdx,rdx
  662dcd:	je     0x662dd9
  662dcf:	mov    rdx,QWORD PTR [rbp-0x18]
  662dd3:	mov    rdx,QWORD PTR [rdx]
  662dd6:	mov    QWORD PTR [rax],rdx
  662dd9:	leave
  662dda:	ret
  662ddb:	nop
  662ddc:	push   rbp
  662ddd:	mov    rbp,rsp
  662de0:	mov    QWORD PTR [rbp-0x8],rdi
  662de4:	leave
  662de5:	ret
  662de6:	push   rbp
  662de7:	mov    rbp,rsp
  662dea:	mov    QWORD PTR [rbp-0x8],rdi
  662dee:	leave
  662def:	ret
  662df0:	push   rbp
  662df1:	mov    rbp,rsp
  662df4:	mov    QWORD PTR [rbp-0x8],rdi
  662df8:	leave
  662df9:	ret
  662dfa:	push   rbp
  662dfb:	mov    rbp,rsp
  662dfe:	mov    QWORD PTR [rbp-0x8],rdi
  662e02:	mov    rax,QWORD PTR [rbp-0x8]
  662e06:	leave
  662e07:	ret
  662e08:	push   rbp
  662e09:	mov    rbp,rsp
  662e0c:	sub    rsp,0x10
  662e10:	mov    QWORD PTR [rbp-0x8],rdi
  662e14:	mov    QWORD PTR [rbp-0x10],rsi
  662e18:	mov    rax,QWORD PTR [rbp-0x8]
  662e1c:	mov    rdi,rax
  662e1f:	call   0x663024
  662e24:	leave
  662e25:	ret
  662e26:	push   rbp
  662e27:	mov    rbp,rsp
  662e2a:	mov    QWORD PTR [rbp-0x8],rdi
  662e2e:	leave
  662e2f:	ret
  662e30:	push   rbp
  662e31:	mov    rbp,rsp
  662e34:	sub    rsp,0x20
  662e38:	mov    QWORD PTR [rbp-0x8],rdi
  662e3c:	mov    QWORD PTR [rbp-0x10],rsi
  662e40:	mov    QWORD PTR [rbp-0x18],rdx
  662e44:	mov    rax,QWORD PTR [rbp-0x10]
  662e48:	mov    rdi,rax
  662e4b:	call   0x13543c0
  662e50:	leave
  662e51:	ret
  662e52:	push   rbp
  662e53:	mov    rbp,rsp
  662e56:	sub    rsp,0x20
  662e5a:	mov    QWORD PTR [rbp-0x18],rdi
  662e5e:	mov    rax,QWORD PTR [rbp-0x18]
  662e62:	mov    rdi,rax
  662e65:	call   0x66302e
  662e6a:	mov    rdx,rax
  662e6d:	lea    rax,[rbp-0x1]
  662e71:	mov    rsi,rdx
  662e74:	mov    rdi,rax
  662e77:	call   0x66294e
  662e7c:	leave
  662e7d:	ret
  662e7e:	push   rbp
  662e7f:	mov    rbp,rsp
  662e82:	mov    QWORD PTR [rbp-0x8],rdi
  662e86:	mov    rax,QWORD PTR [rbp-0x8]
  662e8a:	add    rax,0x20
  662e8e:	leave
  662e8f:	ret
  662e90:	push   rbp
  662e91:	mov    rbp,rsp
  662e94:	push   r12
  662e96:	push   rbx
  662e97:	sub    rsp,0x20
  662e9b:	mov    QWORD PTR [rbp-0x28],rdi
  662e9f:	mov    QWORD PTR [rbp-0x30],rsi
  662ea3:	mov    rax,QWORD PTR [rbp-0x28]
  662ea7:	mov    rdi,rax
  662eaa:	call   0x663040
  662eaf:	mov    QWORD PTR [rbp-0x18],rax
  662eb3:	mov    rax,QWORD PTR [rbp-0x18]
  662eb7:	lea    rbx,[rax+0x20]
  662ebb:	lea    rax,[rbp-0x19]
  662ebf:	mov    rdx,QWORD PTR [rbp-0x28]
  662ec3:	mov    rsi,rdx
  662ec6:	mov    rdi,rax
  662ec9:	call   0x6627aa
  662ece:	lea    rax,[rbp-0x19]
  662ed2:	mov    rdx,QWORD PTR [rbp-0x30]
  662ed6:	mov    rsi,rbx
  662ed9:	mov    rdi,rax
  662edc:	call   0x663064
  662ee1:	jmp    0x662efc
  662ee3:	mov    ebx,edx
  662ee5:	mov    r12,rax
  662ee8:	lea    rax,[rbp-0x19]
  662eec:	mov    rdi,rax
  662eef:	call   0x6627e6
  662ef4:	mov    rax,r12
  662ef7:	movsxd rdx,ebx
  662efa:	jmp    0x662f15
  662efc:	lea    rax,[rbp-0x19]
  662f00:	mov    rdi,rax
  662f03:	call   0x6627e6
  662f08:	mov    rax,QWORD PTR [rbp-0x18]
  662f0c:	add    rsp,0x20
  662f10:	pop    rbx
  662f11:	pop    r12
  662f13:	leave
  662f14:	ret
  662f15:	mov    rdi,rax
  662f18:	call   0x44ae58
  662f1d:	mov    rdx,QWORD PTR [rbp-0x18]
  662f21:	mov    rax,QWORD PTR [rbp-0x28]
  662f25:	mov    rsi,rdx
  662f28:	mov    rdi,rax
  662f2b:	call   0x662828
  662f30:	call   0x44bb88
  662f35:	mov    ebx,edx
  662f37:	mov    r12,rax
  662f3a:	call   0x44bab8
  662f3f:	mov    rax,r12
  662f42:	movsxd rdx,ebx
  662f45:	mov    rdi,rax
  662f48:	call   0x44b828
  662f4d:	nop
  662f4e:	push   rbp
  662f4f:	mov    rbp,rsp
  662f52:	sub    rsp,0x20
  662f56:	mov    QWORD PTR [rbp-0x18],rdi
  662f5a:	mov    rax,QWORD PTR [rbp-0x18]
  662f5e:	mov    rax,QWORD PTR [rax+0x18]
  662f62:	mov    rdx,rax
  662f65:	lea    rax,[rbp-0x10]
  662f69:	mov    rsi,rdx
  662f6c:	mov    rdi,rax
  662f6f:	call   0x6628f6
  662f74:	mov    rax,QWORD PTR [rbp-0x10]
  662f78:	leave
  662f79:	ret
  662f7a:	push   rbp
  662f7b:	mov    rbp,rsp
  662f7e:	mov    QWORD PTR [rbp-0x8],rdi
  662f82:	mov    QWORD PTR [rbp-0x10],rsi
  662f86:	mov    QWORD PTR [rbp-0x18],rdx
  662f8a:	mov    rax,QWORD PTR [rbp-0x8]
  662f8e:	mov    rdx,QWORD PTR [rbp-0x10]
  662f92:	mov    rdx,QWORD PTR [rdx]
  662f95:	mov    QWORD PTR [rax],rdx
  662f98:	mov    rax,QWORD PTR [rbp-0x18]
  662f9c:	movzx  edx,BYTE PTR [rax]
  662f9f:	mov    rax,QWORD PTR [rbp-0x8]
  662fa3:	mov    BYTE PTR [rax+0x8],dl
  662fa6:	leave
  662fa7:	ret
  662fa8:	push   rbp
  662fa9:	mov    rbp,rsp
  662fac:	sub    rsp,0x10
  662fb0:	mov    QWORD PTR [rbp-0x8],rdi
  662fb4:	mov    rax,QWORD PTR [rbp-0x8]
  662fb8:	mov    rax,QWORD PTR [rax]
  662fbb:	mov    rdi,rax
  662fbe:	call   0x44b508
  662fc3:	mov    rdx,QWORD PTR [rbp-0x8]
  662fc7:	mov    QWORD PTR [rdx],rax
  662fca:	mov    rax,QWORD PTR [rbp-0x8]
  662fce:	leave
  662fcf:	ret
  662fd0:	push   rbp
  662fd1:	mov    rbp,rsp
  662fd4:	sub    rsp,0x20
  662fd8:	mov    QWORD PTR [rbp-0x8],rdi
  662fdc:	mov    QWORD PTR [rbp-0x10],rsi
  662fe0:	mov    QWORD PTR [rbp-0x18],rdx
  662fe4:	mov    rax,QWORD PTR [rbp-0x8]
  662fe8:	mov    rdi,rax
  662feb:	call   0x6630a6
  662ff0:	cmp    rax,QWORD PTR [rbp-0x10]
  662ff4:	setb   al
  662ff7:	movzx  eax,al
  662ffa:	test   rax,rax
  662ffd:	setne  al
  663000:	test   al,al
  663002:	je     0x663009
  663004:	call   0x44aef8
  663009:	mov    rdx,QWORD PTR [rbp-0x10]
  66300d:	mov    rax,rdx
  663010:	add    rax,rax
  663013:	add    rax,rdx
  663016:	shl    rax,0x3
  66301a:	mov    rdi,rax
  66301d:	call   0x1355000
  663022:	leave
  663023:	ret
  663024:	push   rbp
  663025:	mov    rbp,rsp
  663028:	mov    QWORD PTR [rbp-0x8],rdi
  66302c:	leave
  66302d:	ret
  66302e:	push   rbp
  66302f:	mov    rbp,rsp
  663032:	mov    QWORD PTR [rbp-0x8],rdi
  663036:	mov    rax,QWORD PTR [rbp-0x8]
  66303a:	add    rax,0x20
  66303e:	leave
  66303f:	ret
  663040:	push   rbp
  663041:	mov    rbp,rsp
  663044:	sub    rsp,0x10
  663048:	mov    QWORD PTR [rbp-0x8],rdi
  66304c:	mov    rax,QWORD PTR [rbp-0x8]
  663050:	mov    edx,0x0
  663055:	mov    esi,0x1
  66305a:	mov    rdi,rax
  66305d:	call   0x6630ba
  663062:	leave
  663063:	ret
  663064:	push   rbp
  663065:	mov    rbp,rsp
  663068:	sub    rsp,0x20
  66306c:	mov    QWORD PTR [rbp-0x8],rdi
  663070:	mov    QWORD PTR [rbp-0x10],rsi
  663074:	mov    QWORD PTR [rbp-0x18],rdx
  663078:	mov    rax,QWORD PTR [rbp-0x10]
  66307c:	mov    rsi,rax
  66307f:	mov    edi,0x10
  663084:	call   0x45d136
  663089:	mov    rdx,rax
  66308c:	test   rdx,rdx
  66308f:	je     0x6630a3
  663091:	mov    rdx,QWORD PTR [rbp-0x18]
  663095:	mov    rcx,QWORD PTR [rdx]
  663098:	mov    QWORD PTR [rax],rcx
  66309b:	mov    rdx,QWORD PTR [rdx+0x8]
  66309f:	mov    QWORD PTR [rax+0x8],rdx
  6630a3:	leave
  6630a4:	ret
  6630a5:	nop
  6630a6:	push   rbp
  6630a7:	mov    rbp,rsp
  6630aa:	mov    QWORD PTR [rbp-0x8],rdi
  6630ae:	movabs rax,0xaaaaaaaaaaaaaaa
  6630b8:	leave
  6630b9:	ret
  6630ba:	push   rbp
  6630bb:	mov    rbp,rsp
  6630be:	sub    rsp,0x20
  6630c2:	mov    QWORD PTR [rbp-0x8],rdi
  6630c6:	mov    QWORD PTR [rbp-0x10],rsi
  6630ca:	mov    QWORD PTR [rbp-0x18],rdx
  6630ce:	mov    rax,QWORD PTR [rbp-0x8]
  6630d2:	mov    rdi,rax
  6630d5:	call   0x66310e
  6630da:	cmp    rax,QWORD PTR [rbp-0x10]
  6630de:	setb   al
  6630e1:	movzx  eax,al
  6630e4:	test   rax,rax
  6630e7:	setne  al
  6630ea:	test   al,al
  6630ec:	je     0x6630f3
  6630ee:	call   0x44aef8
  6630f3:	mov    rdx,QWORD PTR [rbp-0x10]
  6630f7:	mov    rax,rdx
  6630fa:	add    rax,rax
  6630fd:	add    rax,rdx
  663100:	shl    rax,0x4
  663104:	mov    rdi,rax
  663107:	call   0x1355000
  66310c:	leave
  66310d:	ret
  66310e:	push   rbp
  66310f:	mov    rbp,rsp
  663112:	mov    QWORD PTR [rbp-0x8],rdi
  663116:	movabs rax,0x555555555555555
  663120:	leave
  663121:	ret
  663122:	nop
  663123:	nop
  663124:	push   rbp
  663125:	mov    rbp,rsp
  663128:	sub    rsp,0x10
  66312c:	mov    QWORD PTR [rbp-0x8],rdi
  663130:	mov    rax,QWORD PTR [rbp-0x8]
  663134:	mov    edx,0x740
  663139:	mov    esi,0x0
  66313e:	mov    rdi,rax
  663141:	call   0x44b268
  663146:	mov    rax,QWORD PTR [rbp-0x8]
  66314a:	mov    rdx,QWORD PTR [rip+0x182668f]        # 0x1e897e0
  663151:	mov    QWORD PTR [rax+0x230],rdx
  663158:	mov    rax,QWORD PTR [rbp-0x8]
  66315c:	mov    QWORD PTR [rax+0x238],0x0
  663167:	mov    rax,QWORD PTR [rbp-0x8]
  66316b:	mov    rdx,QWORD PTR [rip+0x18278ee]        # 0x1e8aa60
  663172:	mov    QWORD PTR [rax+0x240],rdx
  663179:	mov    rax,QWORD PTR [rbp-0x8]
  66317d:	mov    QWORD PTR [rax+0x248],0x0
  663188:	mov    rax,QWORD PTR [rbp-0x8]
  66318c:	mov    rdx,QWORD PTR [rip+0x1828475]        # 0x1e8b608
  663193:	mov    QWORD PTR [rax+0x250],rdx
  66319a:	mov    rax,QWORD PTR [rbp-0x8]
  66319e:	mov    QWORD PTR [rax+0x258],0x0
  6631a9:	mov    rax,QWORD PTR [rbp-0x8]
  6631ad:	mov    rdx,QWORD PTR [rip+0x1829abc]        # 0x1e8cc70
  6631b4:	mov    QWORD PTR [rax+0x260],rdx
  6631bb:	mov    rax,QWORD PTR [rbp-0x8]
  6631bf:	mov    QWORD PTR [rax+0x268],0x0
  6631ca:	mov    rax,QWORD PTR [rbp-0x8]
  6631ce:	mov    rdx,QWORD PTR [rip+0x1829413]        # 0x1e8c5e8
  6631d5:	mov    QWORD PTR [rax+0x270],rdx
  6631dc:	mov    rax,QWORD PTR [rbp-0x8]
  6631e0:	mov    QWORD PTR [rax+0x278],0x0
  6631eb:	mov    rax,QWORD PTR [rbp-0x8]
  6631ef:	mov    rdx,QWORD PTR [rip+0x182900a]        # 0x1e8c200
  6631f6:	mov    QWORD PTR [rax+0x280],rdx
  6631fd:	mov    rax,QWORD PTR [rbp-0x8]
  663201:	mov    QWORD PTR [rax+0x288],0x0
  66320c:	mov    rax,QWORD PTR [rbp-0x8]
  663210:	mov    rdx,QWORD PTR [rip+0x1827279]        # 0x1e8a490
  663217:	mov    QWORD PTR [rax+0x290],rdx
  66321e:	mov    rax,QWORD PTR [rbp-0x8]
  663222:	mov    QWORD PTR [rax+0x298],0x0
  66322d:	mov    rax,QWORD PTR [rbp-0x8]
  663231:	mov    rdx,QWORD PTR [rip+0x18298f0]        # 0x1e8cb28
  663238:	mov    QWORD PTR [rax+0x2b0],rdx
  66323f:	mov    rax,QWORD PTR [rbp-0x8]
  663243:	mov    QWORD PTR [rax+0x2b8],0x0
  66324e:	mov    rax,QWORD PTR [rbp-0x8]
  663252:	mov    rdx,QWORD PTR [rip+0x182635f]        # 0x1e895b8
  663259:	mov    QWORD PTR [rax+0x2a0],rdx
  663260:	mov    rax,QWORD PTR [rbp-0x8]
  663264:	mov    QWORD PTR [rax+0x2a8],0x0
  66326f:	mov    rax,QWORD PTR [rbp-0x8]
  663273:	mov    rdx,QWORD PTR [rip+0x1828d46]        # 0x1e8bfc0
  66327a:	mov    QWORD PTR [rax+0x2c0],rdx
  663281:	mov    rax,QWORD PTR [rbp-0x8]
  663285:	mov    QWORD PTR [rax+0x2c8],0x0
  663290:	mov    rax,QWORD PTR [rbp-0x8]
  663294:	mov    rdx,QWORD PTR [rip+0x18298ad]        # 0x1e8cb48
  66329b:	mov    QWORD PTR [rax+0x320],rdx
  6632a2:	mov    rax,QWORD PTR [rbp-0x8]
  6632a6:	mov    QWORD PTR [rax+0x328],0x0
  6632b1:	mov    rax,QWORD PTR [rbp-0x8]
  6632b5:	mov    rdx,QWORD PTR [rip+0x182750c]        # 0x1e8a7c8
  6632bc:	mov    QWORD PTR [rax+0x330],rdx
  6632c3:	mov    rax,QWORD PTR [rbp-0x8]
  6632c7:	mov    QWORD PTR [rax+0x338],0x0
  6632d2:	mov    rax,QWORD PTR [rbp-0x8]
  6632d6:	mov    rdx,QWORD PTR [rip+0x182a3e3]        # 0x1e8d6c0
  6632dd:	mov    QWORD PTR [rax+0x2d0],rdx
  6632e4:	mov    rax,QWORD PTR [rbp-0x8]
  6632e8:	mov    QWORD PTR [rax+0x2d8],0x0
  6632f3:	mov    rax,QWORD PTR [rbp-0x8]
  6632f7:	mov    rdx,QWORD PTR [rip+0x182ac72]        # 0x1e8df70
  6632fe:	mov    QWORD PTR [rax+0x510],rdx
  663305:	mov    rax,QWORD PTR [rbp-0x8]
  663309:	mov    QWORD PTR [rax+0x518],0x0
  663314:	mov    rax,QWORD PTR [rbp-0x8]
  663318:	mov    rdx,QWORD PTR [rip+0x1829361]        # 0x1e8c680
  66331f:	mov    QWORD PTR [rax+0x2e0],rdx
  663326:	mov    rax,QWORD PTR [rbp-0x8]
  66332a:	mov    QWORD PTR [rax+0x2e8],0x0
  663335:	mov    rax,QWORD PTR [rbp-0x8]
  663339:	mov    rdx,QWORD PTR [rip+0x1829108]        # 0x1e8c448
  663340:	mov    QWORD PTR [rax+0x3a0],rdx
  663347:	mov    rax,QWORD PTR [rbp-0x8]
  66334b:	mov    QWORD PTR [rax+0x3a8],0x0
  663356:	mov    rax,QWORD PTR [rbp-0x8]
  66335a:	mov    rdx,QWORD PTR [rip+0x182713f]        # 0x1e8a4a0
  663361:	mov    QWORD PTR [rax+0x340],rdx
  663368:	mov    rax,QWORD PTR [rbp-0x8]
  66336c:	mov    QWORD PTR [rax+0x348],0x0
  663377:	mov    rax,QWORD PTR [rbp-0x8]
  66337b:	mov    rdx,QWORD PTR [rip+0x18266ee]        # 0x1e89a70
  663382:	mov    QWORD PTR [rax+0x350],rdx
  663389:	mov    rax,QWORD PTR [rbp-0x8]
  66338d:	mov    QWORD PTR [rax+0x358],0x0
  663398:	mov    rax,QWORD PTR [rbp-0x8]
  66339c:	mov    rdx,QWORD PTR [rip+0x1826945]        # 0x1e89ce8
  6633a3:	mov    QWORD PTR [rax+0x360],rdx
  6633aa:	mov    rax,QWORD PTR [rbp-0x8]
  6633ae:	mov    QWORD PTR [rax+0x368],0x0
  6633b9:	mov    rax,QWORD PTR [rbp-0x8]
  6633bd:	mov    rdx,QWORD PTR [rip+0x1828e44]        # 0x1e8c208
  6633c4:	mov    QWORD PTR [rax+0x370],rdx
  6633cb:	mov    rax,QWORD PTR [rbp-0x8]
  6633cf:	mov    QWORD PTR [rax+0x378],0x0
  6633da:	mov    rax,QWORD PTR [rbp-0x8]
  6633de:	mov    rdx,QWORD PTR [rip+0x1828f13]        # 0x1e8c2f8
  6633e5:	mov    QWORD PTR [rax+0x380],rdx
  6633ec:	mov    rax,QWORD PTR [rbp-0x8]
  6633f0:	mov    QWORD PTR [rax+0x388],0x0
  6633fb:	mov    rax,QWORD PTR [rbp-0x8]
  6633ff:	mov    rdx,QWORD PTR [rip+0x1826b3a]        # 0x1e89f40
  663406:	mov    QWORD PTR [rax+0x390],rdx
  66340d:	mov    rax,QWORD PTR [rbp-0x8]
  663411:	mov    QWORD PTR [rax+0x398],0x0
  66341c:	mov    rax,QWORD PTR [rbp-0x8]
  663420:	mov    rdx,QWORD PTR [rip+0x1829fd9]        # 0x1e8d400
  663427:	mov    QWORD PTR [rax+0x3b0],rdx
  66342e:	mov    rax,QWORD PTR [rbp-0x8]
  663432:	mov    QWORD PTR [rax+0x3b8],0x0
  66343d:	mov    rax,QWORD PTR [rbp-0x8]
  663441:	mov    rdx,QWORD PTR [rip+0x182afa0]        # 0x1e8e3e8
  663448:	mov    QWORD PTR [rax+0x3c0],rdx
  66344f:	mov    rax,QWORD PTR [rbp-0x8]
  663453:	mov    QWORD PTR [rax+0x3c8],0x0
  66345e:	mov    rax,QWORD PTR [rbp-0x8]
  663462:	mov    rdx,QWORD PTR [rip+0x182833f]        # 0x1e8b7a8
  663469:	mov    QWORD PTR [rax+0x3d0],rdx
  663470:	mov    rax,QWORD PTR [rbp-0x8]
  663474:	mov    QWORD PTR [rax+0x3d8],0x0
  66347f:	mov    rax,QWORD PTR [rbp-0x8]
  663483:	mov    rdx,QWORD PTR [rip+0x182811e]        # 0x1e8b5a8
  66348a:	mov    QWORD PTR [rax+0x3e0],rdx
  663491:	mov    rax,QWORD PTR [rbp-0x8]
  663495:	mov    QWORD PTR [rax+0x3e8],0x0
  6634a0:	mov    rax,QWORD PTR [rbp-0x8]
  6634a4:	mov    rdx,QWORD PTR [rip+0x182879d]        # 0x1e8bc48
  6634ab:	mov    QWORD PTR [rax+0x3f0],rdx
  6634b2:	mov    rax,QWORD PTR [rbp-0x8]
  6634b6:	mov    QWORD PTR [rax+0x3f8],0x0
  6634c1:	mov    rax,QWORD PTR [rbp-0x8]
  6634c5:	mov    rdx,QWORD PTR [rip+0x18283ac]        # 0x1e8b878
  6634cc:	mov    QWORD PTR [rax+0x400],rdx
  6634d3:	mov    rax,QWORD PTR [rbp-0x8]
  6634d7:	mov    QWORD PTR [rax+0x408],0x0
  6634e2:	mov    rax,QWORD PTR [rbp-0x8]
  6634e6:	mov    rdx,QWORD PTR [rip+0x1829b63]        # 0x1e8d050
  6634ed:	mov    QWORD PTR [rax+0x410],rdx
  6634f4:	mov    rax,QWORD PTR [rbp-0x8]
  6634f8:	mov    QWORD PTR [rax+0x418],0x0
  663503:	mov    rax,QWORD PTR [rbp-0x8]
  663507:	mov    rdx,QWORD PTR [rip+0x18272d2]        # 0x1e8a7e0
  66350e:	mov    QWORD PTR [rax+0x420],rdx
  663515:	mov    rax,QWORD PTR [rbp-0x8]
  663519:	mov    QWORD PTR [rax+0x428],0x0
  663524:	mov    rax,QWORD PTR [rbp-0x8]
  663528:	mov    rdx,QWORD PTR [rip+0x1826f19]        # 0x1e8a448
  66352f:	mov    QWORD PTR [rax+0x430],rdx
  663536:	mov    rax,QWORD PTR [rbp-0x8]
  66353a:	mov    QWORD PTR [rax+0x438],0x0
  663545:	mov    rax,QWORD PTR [rbp-0x8]
  663549:	mov    rdx,QWORD PTR [rip+0x1826c40]        # 0x1e8a190
  663550:	mov    QWORD PTR [rax+0x440],rdx
  663557:	mov    rax,QWORD PTR [rbp-0x8]
  66355b:	mov    QWORD PTR [rax+0x448],0x0
  663566:	mov    rax,QWORD PTR [rbp-0x8]
  66356a:	mov    rdx,QWORD PTR [rip+0x1828e2f]        # 0x1e8c3a0
  663571:	mov    QWORD PTR [rax+0x450],rdx
  663578:	mov    rax,QWORD PTR [rbp-0x8]
  66357c:	mov    QWORD PTR [rax+0x458],0x0
  663587:	mov    rax,QWORD PTR [rbp-0x8]
  66358b:	mov    rdx,QWORD PTR [rip+0x182928e]        # 0x1e8c820
  663592:	mov    QWORD PTR [rax+0x460],rdx
  663599:	mov    rax,QWORD PTR [rbp-0x8]
  66359d:	mov    QWORD PTR [rax+0x468],0x0
  6635a8:	mov    rax,QWORD PTR [rbp-0x8]
  6635ac:	mov    rdx,QWORD PTR [rip+0x1828c0d]        # 0x1e8c1c0
  6635b3:	mov    QWORD PTR [rax+0x470],rdx
  6635ba:	mov    rax,QWORD PTR [rbp-0x8]
  6635be:	mov    QWORD PTR [rax+0x478],0x0
  6635c9:	mov    rax,QWORD PTR [rbp-0x8]
  6635cd:	mov    rdx,QWORD PTR [rip+0x1828e4c]        # 0x1e8c420
  6635d4:	mov    QWORD PTR [rax+0x480],rdx
  6635db:	mov    rax,QWORD PTR [rbp-0x8]
  6635df:	mov    QWORD PTR [rax+0x488],0x0
  6635ea:	mov    rax,QWORD PTR [rbp-0x8]
  6635ee:	mov    rdx,QWORD PTR [rip+0x1829d83]        # 0x1e8d378
  6635f5:	mov    QWORD PTR [rax+0x6a0],rdx
  6635fc:	mov    rax,QWORD PTR [rbp-0x8]
  663600:	mov    QWORD PTR [rax+0x6a8],0x0
  66360b:	mov    rax,QWORD PTR [rbp-0x8]
  66360f:	mov    rdx,QWORD PTR [rip+0x18263f2]        # 0x1e89a08
  663616:	mov    QWORD PTR [rax+0x490],rdx
  66361d:	mov    rax,QWORD PTR [rbp-0x8]
  663621:	mov    QWORD PTR [rax+0x498],0x0
  66362c:	mov    rax,QWORD PTR [rbp-0x8]
  663630:	mov    rdx,QWORD PTR [rip+0x1827349]        # 0x1e8a980
  663637:	mov    QWORD PTR [rax+0x4a0],rdx
  66363e:	mov    rax,QWORD PTR [rbp-0x8]
  663642:	mov    QWORD PTR [rax+0x4a8],0x0
  66364d:	mov    rax,QWORD PTR [rbp-0x8]
  663651:	mov    rdx,QWORD PTR [rip+0x1826078]        # 0x1e896d0
  663658:	mov    QWORD PTR [rax+0x4b0],rdx
  66365f:	mov    rax,QWORD PTR [rbp-0x8]
  663663:	mov    QWORD PTR [rax+0x4b8],0x0
  66366e:	mov    rax,QWORD PTR [rbp-0x8]
  663672:	mov    rdx,QWORD PTR [rip+0x1827a7f]        # 0x1e8b0f8
  663679:	mov    QWORD PTR [rax+0x4c0],rdx
  663680:	mov    rax,QWORD PTR [rbp-0x8]
  663684:	mov    QWORD PTR [rax+0x4c8],0x0
  66368f:	mov    rax,QWORD PTR [rbp-0x8]
  663693:	mov    rdx,QWORD PTR [rip+0x1828696]        # 0x1e8bd30
  66369a:	mov    QWORD PTR [rax+0x4d0],rdx
  6636a1:	mov    rax,QWORD PTR [rbp-0x8]
  6636a5:	mov    QWORD PTR [rax+0x4d8],0x0
  6636b0:	mov    rax,QWORD PTR [rbp-0x8]
  6636b4:	mov    rdx,QWORD PTR [rip+0x18292a5]        # 0x1e8c960
  6636bb:	mov    QWORD PTR [rax+0x500],rdx
  6636c2:	mov    rax,QWORD PTR [rbp-0x8]
  6636c6:	mov    QWORD PTR [rax+0x508],0x0
  6636d1:	mov    rax,QWORD PTR [rbp-0x8]
  6636d5:	mov    rdx,QWORD PTR [rip+0x18273cc]        # 0x1e8aaa8
  6636dc:	mov    QWORD PTR [rax+0x520],rdx
  6636e3:	mov    rax,QWORD PTR [rbp-0x8]
  6636e7:	mov    QWORD PTR [rax+0x528],0x0
  6636f2:	mov    rax,QWORD PTR [rbp-0x8]
  6636f6:	mov    rdx,QWORD PTR [rip+0x1829af3]        # 0x1e8d1f0
  6636fd:	mov    QWORD PTR [rax+0x530],rdx
  663704:	mov    rax,QWORD PTR [rbp-0x8]
  663708:	mov    QWORD PTR [rax+0x538],0x0
  663713:	mov    rax,QWORD PTR [rbp-0x8]
  663717:	mov    rdx,QWORD PTR [rip+0x182625a]        # 0x1e89978
  66371e:	mov    QWORD PTR [rax+0x540],rdx
  663725:	mov    rax,QWORD PTR [rbp-0x8]
  663729:	mov    QWORD PTR [rax+0x548],0x0
  663734:	mov    rax,QWORD PTR [rbp-0x8]
  663738:	mov    rdx,QWORD PTR [rip+0x1826e59]        # 0x1e8a598
  66373f:	mov    QWORD PTR [rax+0x550],rdx
  663746:	mov    rax,QWORD PTR [rbp-0x8]
  66374a:	mov    QWORD PTR [rax+0x558],0x0
  663755:	mov    rax,QWORD PTR [rbp-0x8]
  663759:	mov    rdx,QWORD PTR [rip+0x18268a8]        # 0x1e8a008
  663760:	mov    QWORD PTR [rax+0x570],rdx
  663767:	mov    rax,QWORD PTR [rbp-0x8]
  66376b:	mov    QWORD PTR [rax+0x578],0x0
  663776:	mov    rax,QWORD PTR [rbp-0x8]
  66377a:	mov    rdx,QWORD PTR [rip+0x182611f]        # 0x1e898a0
  663781:	mov    QWORD PTR [rax+0x580],rdx
  663788:	mov    rax,QWORD PTR [rbp-0x8]
  66378c:	mov    QWORD PTR [rax+0x588],0x0
  663797:	mov    rax,QWORD PTR [rbp-0x8]
  66379b:	mov    rdx,QWORD PTR [rip+0x1827e7e]        # 0x1e8b620
  6637a2:	mov    QWORD PTR [rax+0x590],rdx
  6637a9:	mov    rax,QWORD PTR [rbp-0x8]
  6637ad:	mov    QWORD PTR [rax+0x598],0x0
  6637b8:	mov    rax,QWORD PTR [rbp-0x8]
  6637bc:	mov    rdx,QWORD PTR [rip+0x1827385]        # 0x1e8ab48
  6637c3:	mov    QWORD PTR [rax+0x5a0],rdx
  6637ca:	mov    rax,QWORD PTR [rbp-0x8]
  6637ce:	mov    QWORD PTR [rax+0x5a8],0x0
  6637d9:	mov    rax,QWORD PTR [rbp-0x8]
  6637dd:	mov    rdx,QWORD PTR [rip+0x1828c24]        # 0x1e8c408
  6637e4:	mov    QWORD PTR [rax+0x600],rdx
  6637eb:	mov    rax,QWORD PTR [rbp-0x8]
  6637ef:	mov    QWORD PTR [rax+0x608],0x0
  6637fa:	mov    rax,QWORD PTR [rbp-0x8]
  6637fe:	mov    rdx,QWORD PTR [rip+0x182aa0b]        # 0x1e8e210
  663805:	mov    QWORD PTR [rax+0x5b0],rdx
  66380c:	mov    rax,QWORD PTR [rbp-0x8]
  663810:	mov    QWORD PTR [rax+0x5b8],0x0
  66381b:	mov    rax,QWORD PTR [rbp-0x8]
  66381f:	mov    rdx,QWORD PTR [rip+0x1829152]        # 0x1e8c978
  663826:	mov    QWORD PTR [rax+0x5c0],rdx
  66382d:	mov    rax,QWORD PTR [rbp-0x8]
  663831:	mov    QWORD PTR [rax+0x5c8],0x0
  66383c:	mov    rax,QWORD PTR [rbp-0x8]
  663840:	mov    rdx,QWORD PTR [rip+0x1828821]        # 0x1e8c068
  663847:	mov    QWORD PTR [rax+0x5f0],rdx
  66384e:	mov    rax,QWORD PTR [rbp-0x8]
  663852:	mov    QWORD PTR [rax+0x5f8],0x0
  66385d:	mov    rax,QWORD PTR [rbp-0x8]
  663861:	mov    rdx,QWORD PTR [rip+0x1826808]        # 0x1e8a070
  663868:	mov    QWORD PTR [rax+0x610],rdx
  66386f:	mov    rax,QWORD PTR [rbp-0x8]
  663873:	mov    QWORD PTR [rax+0x618],0x0
  66387e:	mov    rax,QWORD PTR [rbp-0x8]
  663882:	mov    rdx,QWORD PTR [rip+0x1828c77]        # 0x1e8c500
  663889:	mov    QWORD PTR [rax+0x300],rdx
  663890:	mov    rax,QWORD PTR [rbp-0x8]
  663894:	mov    QWORD PTR [rax+0x308],0x0
  66389f:	mov    rax,QWORD PTR [rbp-0x8]
  6638a3:	mov    rdx,QWORD PTR [rip+0x1827ca6]        # 0x1e8b550
  6638aa:	mov    QWORD PTR [rax+0x310],rdx
  6638b1:	mov    rax,QWORD PTR [rbp-0x8]
  6638b5:	mov    QWORD PTR [rax+0x318],0x0
  6638c0:	mov    rax,QWORD PTR [rbp-0x8]
  6638c4:	mov    rdx,QWORD PTR [rip+0x18282e5]        # 0x1e8bbb0
  6638cb:	mov    QWORD PTR [rax+0x640],rdx
  6638d2:	mov    rax,QWORD PTR [rbp-0x8]
  6638d6:	mov    QWORD PTR [rax+0x648],0x0
  6638e1:	mov    rax,QWORD PTR [rbp-0x8]
  6638e5:	mov    rdx,QWORD PTR [rip+0x18280cc]        # 0x1e8b9b8
  6638ec:	mov    QWORD PTR [rax+0x620],rdx
  6638f3:	mov    rax,QWORD PTR [rbp-0x8]
  6638f7:	mov    QWORD PTR [rax+0x628],0x0
  663902:	mov    rax,QWORD PTR [rbp-0x8]
  663906:	mov    rdx,QWORD PTR [rip+0x1827abb]        # 0x1e8b3c8
  66390d:	mov    QWORD PTR [rax+0x690],rdx
  663914:	mov    rax,QWORD PTR [rbp-0x8]
  663918:	mov    QWORD PTR [rax+0x698],0x0
  663923:	mov    rax,QWORD PTR [rbp-0x8]
  663927:	mov    rdx,QWORD PTR [rip+0x18265b2]        # 0x1e89ee0
  66392e:	mov    QWORD PTR [rax+0x630],rdx
  663935:	mov    rax,QWORD PTR [rbp-0x8]
  663939:	mov    QWORD PTR [rax+0x638],0x0
  663944:	mov    rax,QWORD PTR [rbp-0x8]
  663948:	mov    rdx,QWORD PTR [rip+0x1829ee9]        # 0x1e8d838
  66394f:	mov    QWORD PTR [rax+0x650],rdx
  663956:	mov    rax,QWORD PTR [rbp-0x8]
  66395a:	mov    QWORD PTR [rax+0x658],0x0
  663965:	mov    rax,QWORD PTR [rbp-0x8]
  663969:	mov    rdx,QWORD PTR [rip+0x1826bf8]        # 0x1e8a568
  663970:	mov    QWORD PTR [rax+0x660],rdx
  663977:	mov    rax,QWORD PTR [rbp-0x8]
  66397b:	mov    QWORD PTR [rax+0x668],0x0
  663986:	mov    rax,QWORD PTR [rbp-0x8]
  66398a:	mov    rdx,QWORD PTR [rip+0x182936f]        # 0x1e8cd00
  663991:	mov    QWORD PTR [rax+0x670],rdx
  663998:	mov    rax,QWORD PTR [rbp-0x8]
  66399c:	mov    QWORD PTR [rax+0x678],0x0
  6639a7:	mov    rax,QWORD PTR [rbp-0x8]
  6639ab:	mov    rdx,QWORD PTR [rip+0x182ab26]        # 0x1e8e4d8
  6639b2:	mov    QWORD PTR [rax+0x680],rdx
  6639b9:	mov    rax,QWORD PTR [rbp-0x8]
  6639bd:	mov    QWORD PTR [rax+0x688],0x0
  6639c8:	mov    rax,QWORD PTR [rbp-0x8]
  6639cc:	mov    rdx,QWORD PTR [rip+0x1826445]        # 0x1e89e18
  6639d3:	mov    QWORD PTR [rax+0x6b0],rdx
  6639da:	mov    rax,QWORD PTR [rbp-0x8]
  6639de:	mov    QWORD PTR [rax+0x6b8],0x0
  6639e9:	mov    rax,QWORD PTR [rbp-0x8]
  6639ed:	mov    rdx,QWORD PTR [rip+0x182858c]        # 0x1e8bf80
  6639f4:	mov    QWORD PTR [rax+0x6c0],rdx
  6639fb:	mov    rax,QWORD PTR [rbp-0x8]
  6639ff:	mov    QWORD PTR [rax+0x6c8],0x0
  663a0a:	mov    rax,QWORD PTR [rbp-0x8]
  663a0e:	mov    rdx,QWORD PTR [rip+0x182a6db]        # 0x1e8e0f0
  663a15:	mov    QWORD PTR [rax+0x6d0],rdx
  663a1c:	mov    rax,QWORD PTR [rbp-0x8]
  663a20:	mov    QWORD PTR [rax+0x6d8],0x0
  663a2b:	mov    rax,QWORD PTR [rbp-0x8]
  663a2f:	mov    rdx,QWORD PTR [rip+0x182826a]        # 0x1e8bca0
  663a36:	mov    QWORD PTR [rax+0x6e0],rdx
  663a3d:	mov    rax,QWORD PTR [rbp-0x8]
  663a41:	mov    QWORD PTR [rax+0x6e8],0x0
  663a4c:	mov    rax,QWORD PTR [rbp-0x8]
  663a50:	mov    rdx,QWORD PTR [rip+0x1826479]        # 0x1e89ed0
  663a57:	mov    QWORD PTR [rax+0x6f0],rdx
  663a5e:	mov    rax,QWORD PTR [rbp-0x8]
  663a62:	mov    QWORD PTR [rax+0x6f8],0x0
  663a6d:	leave
  663a6e:	ret
  663a6f:	nop
  663a70:	push   rbp
  663a71:	mov    rbp,rsp
  663a74:	mov    QWORD PTR [rbp-0x8],rdi
  663a78:	leave
  663a79:	ret
  663a7a:	push   rbp
  663a7b:	mov    rbp,rsp
  663a7e:	push   rbx
  663a7f:	sub    rsp,0x38
  663a83:	mov    QWORD PTR [rbp-0x28],rdi
  663a87:	mov    DWORD PTR [rbp-0x2c],esi
  663a8a:	mov    QWORD PTR [rbp-0x38],rdx
  663a8e:	mov    DWORD PTR [rbp-0x3c],ecx
  663a91:	cmp    QWORD PTR [rbp-0x38],0x0
  663a96:	je     0x663aae
  663a98:	mov    rax,QWORD PTR [rbp-0x38]
  663a9c:	movzx  eax,BYTE PTR [rax]
  663a9f:	cmp    al,0x1f
  663aa1:	jbe    0x663aae
  663aa3:	mov    rax,QWORD PTR [rbp-0x38]
  663aa7:	movzx  eax,BYTE PTR [rax]
  663aaa:	cmp    al,0x73
  663aac:	jbe    0x663af6
  663aae:	cmp    QWORD PTR [rbp-0x38],0x0
  663ab3:	je     0x663ac1
  663ab5:	mov    rax,QWORD PTR [rbp-0x38]
  663ab9:	movzx  eax,BYTE PTR [rax]
  663abc:	movzx  eax,al
  663abf:	jmp    0x663ac6
  663ac1:	mov    eax,0xffffffff
  663ac6:	mov    ecx,DWORD PTR [rbp-0x3c]
  663ac9:	mov    edx,DWORD PTR [rbp-0x2c]
  663acc:	mov    r9d,ecx
  663acf:	mov    r8d,edx
  663ad2:	mov    ecx,eax
  663ad4:	lea    rdx,[rip+0xd494ae]        # 0x13acf89
  663adb:	lea    rsi,[rip+0xd46cfe]        # 0x13aa7e0
  663ae2:	mov    edi,0x1000003
  663ae7:	mov    eax,0x0
  663aec:	call   0xf6029c
  663af1:	jmp    0x663bcd
  663af6:	mov    rax,QWORD PTR [rbp-0x38]
  663afa:	movzx  eax,BYTE PTR [rax]
  663afd:	mov    BYTE PTR [rbp-0x11],al
  663b00:	movzx  edx,BYTE PTR [rbp-0x11]
  663b04:	mov    rax,QWORD PTR [rbp-0x28]
  663b08:	movsxd rdx,edx
  663b0b:	shl    rdx,0x4
  663b0f:	mov    rax,QWORD PTR [rdx+rax*1]
  663b13:	test   rax,rax
  663b16:	je     0x663bcd
  663b1c:	call   0x10c8250
  663b21:	test   al,al
  663b23:	sete   al
  663b26:	test   al,al
  663b28:	jne    0x663bcc
  663b2e:	movzx  edx,BYTE PTR [rbp-0x11]
  663b32:	mov    rax,QWORD PTR [rbp-0x28]
  663b36:	movsxd rdx,edx
  663b39:	shl    rdx,0x4
  663b3d:	mov    rax,QWORD PTR [rdx+rax*1]
  663b41:	and    eax,0x1
  663b44:	test   al,al
  663b46:	je     0x663b88
  663b48:	movzx  edx,BYTE PTR [rbp-0x11]
  663b4c:	mov    rax,QWORD PTR [rbp-0x28]
  663b50:	movsxd rdx,edx
  663b53:	shl    rdx,0x4
  663b57:	add    rax,rdx
  663b5a:	add    rax,0x8
  663b5e:	mov    rax,QWORD PTR [rax]
  663b61:	add    rax,QWORD PTR [rbp-0x28]
  663b65:	mov    rdx,QWORD PTR [rax]
  663b68:	movzx  ecx,BYTE PTR [rbp-0x11]
  663b6c:	mov    rax,QWORD PTR [rbp-0x28]
  663b70:	movsxd rcx,ecx
  663b73:	shl    rcx,0x4
  663b77:	mov    rax,QWORD PTR [rcx+rax*1]
  663b7b:	sub    rax,0x1
  663b7f:	lea    rax,[rdx+rax*1]
  663b83:	mov    rax,QWORD PTR [rax]
  663b86:	jmp    0x663b9b
  663b88:	movzx  edx,BYTE PTR [rbp-0x11]
  663b8c:	mov    rax,QWORD PTR [rbp-0x28]
  663b90:	movsxd rdx,edx
  663b93:	shl    rdx,0x4
  663b97:	mov    rax,QWORD PTR [rdx+rax*1]
  663b9b:	movzx  ecx,BYTE PTR [rbp-0x11]
  663b9f:	mov    rdx,QWORD PTR [rbp-0x28]
  663ba3:	movsxd rcx,ecx
  663ba6:	shl    rcx,0x4
  663baa:	add    rdx,rcx
  663bad:	add    rdx,0x8
  663bb1:	mov    rdx,QWORD PTR [rdx]
  663bb4:	mov    rbx,rdx
  663bb7:	add    rbx,QWORD PTR [rbp-0x28]
  663bbb:	mov    ecx,DWORD PTR [rbp-0x3c]
  663bbe:	mov    rdx,QWORD PTR [rbp-0x38]
  663bc2:	mov    esi,DWORD PTR [rbp-0x2c]
  663bc5:	mov    rdi,rbx
  663bc8:	call   rax
  663bca:	jmp    0x663bcd
  663bcc:	nop
  663bcd:	add    rsp,0x38
  663bd1:	pop    rbx
  663bd2:	leave
  663bd3:	ret

